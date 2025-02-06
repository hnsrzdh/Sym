using MathNet.Numerics;
using MathNet.Numerics.Distributions;
using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Sym.Core.UseCases
{
    public class ModelUseCase : IModelUseCase
    {
        private readonly IFormulaUseCase _formulaService;

        public ModelUseCase(IFormulaUseCase formulaService)
        {
            _formulaService = formulaService;
        }

        private async Task<bool> PreProcess(Model model)
        {
            foreach (var formula in model.Formules)
            {
                foreach (var parameter in formula.Parameters)
                {
                    if (parameter is TypeA)
                    {
                        var typeA = parameter as TypeA;
                        if (typeA.Observations.Count == 0)
                            throw new Exception($"parameter {parameter.Name} doesn't have any observation");

                        double sum = 0;
                        foreach (var val in typeA.Observations)
                        {
                            sum += val;
                        }
                        double mean = sum / typeA.Observations.Count;
                        typeA.Value = mean;
                        if (typeA.UncertaintyEvaluation == TypeAUncertaintyEvaluations.Experimental)
                        {
                            double sump = 0;
                            foreach (var val in typeA.Observations)
                            {
                                sump += Math.Pow(val - mean, 2);
                            }

                            double stdiv = Math.Sqrt(sump / (typeA.Observations.Count - 1));
                            typeA.StandardUncertainty = stdiv / Math.Sqrt(typeA.Observations.Count);
                            typeA.DoF = typeA.Observations.Count - 1;
                        }
                        else
                        {
                            typeA.StandardUncertainty = typeA.StandardDeviation / Math.Sqrt(typeA.Observations.Count);
                            typeA.DoF = typeA.Observations.Count - 1;
                        }
                    }
                    else if (parameter is TypeBExpandedUncertainty)
                    {
                        var typeB = parameter as TypeBExpandedUncertainty;
                        typeB.StandardUncertainty = typeB.ExpandedUncertainty / typeB.Distribution.CoverageFactor;
                        typeB.DoF = -1;
                    }
                    else if (parameter is TypeBStandardUncertainty)
                    {
                        var typeB = parameter as TypeBStandardUncertainty;
                        typeB.DoF = -1;
                    }
                    else if (parameter is TypeBLimitOfError)
                    {
                        var typeB = parameter as TypeBLimitOfError;
                        typeB.StandardUncertainty = typeB.LimitOfError / Math.Sqrt(3);
                        typeB.DoF = -1;
                    }
                    else if (parameter is TypeBNormalRelativeLimitOfError)
                    {
                        var typeB = parameter as TypeBNormalRelativeLimitOfError;
                        double da = Math.Max(typeB.RelativeStandardUncertainty * typeB.Value / 100.0, typeB.MinimumStandardUncertainty);
                        typeB.StandardUncertainty = da;
                        typeB.DoF = -1;
                    }
                    else if (parameter is TypeBRectangularRelativeLimitOfError)
                    {
                        var typeB = parameter as TypeBRectangularRelativeLimitOfError;
                        double da = Math.Max(typeB.RelativeLimitOfError * typeB.Value / 100.0, typeB.MinimumLimitOfError);
                        typeB.StandardUncertainty = da / Math.Sqrt(3);
                        typeB.DoF = -1;
                    }
                    else if (parameter is TypeBTriangularRelativeLimitOfError)
                    {
                        var typeB = parameter as TypeBTriangularRelativeLimitOfError;
                        double da = Math.Max(typeB.RelativeLimitOfError * typeB.Value / 100.0, typeB.MinimumLimitOfError);
                        typeB.StandardUncertainty = da / Math.Sqrt(6);
                        typeB.DoF = -1;
                    }
                    else if (parameter is TypeBNormalProbabilityDistribution)
                    {
                        var typeB = parameter as TypeBNormalProbabilityDistribution;
                        typeB.DoF = -1;
                    }
                    else if (parameter is TypeBRectangularProbabilityDistribution)
                    {
                        var typeB = parameter as TypeBRectangularProbabilityDistribution;
                        double uu = typeB.HalfWidthOfLimit / Math.Sqrt(3);
                        double du = typeB.RelativeErrorOfUncertainty * uu / 100.0;
                        int dof = -1;
                        if (typeB.RelativeErrorOfUncertainty > 0)
                            dof = (int)Math.Round(1.0 / (typeB.RelativeErrorOfUncertainty * typeB.RelativeErrorOfUncertainty / 10000.0) / 2);

                        typeB.StandardUncertainty = uu;
                        typeB.DoF = -1;
                    }
                    else if (parameter is TypeBTriangularProbabilityDistribution)
                    {
                        var typeB = parameter as TypeBTriangularProbabilityDistribution;
                        double uu = typeB.HalfWidthOfLimit / Math.Sqrt(6);
                        double du = typeB.RelativeErrorOfUncertainty * uu / 100.0;
                        int dof = -1;
                        if (typeB.RelativeErrorOfUncertainty > 0)
                            dof = (int)Math.Round(1.0 / (typeB.RelativeErrorOfUncertainty * typeB.RelativeErrorOfUncertainty / 10000.0) / 2);

                        typeB.StandardUncertainty = uu;
                        typeB.DoF = -1;
                    }
                }
            }
            return true;
        }

        public async Task<Model> CalculateGUF(Model model)
        {
            var preprocess = await PreProcess(model);
            if(preprocess==false)
                return model;

            foreach (var formula in model.Formules)
            {
                var curFormula =await _formulaService.Evaluate(formula);
            }

            return model;
        }

        public async Task<Model> CalculateRegression(Model model)
        {
            foreach (var regression in model.Regressions)
            {
                if(regression.Quantities.Count==0 ||
                    regression.ExpandedUncertainies.Count!= regression.Quantities.Count)
                    continue;

                List<double> xs = new List<double>();
                List<double> ys = new List<double>();
                int counter = -1;
                for (int ii = 0; ii < regression.Quantities.Count; ii++)
                {
                    var pName = regression.Quantities[ii];
                    var uName=regression.ExpandedUncertainies[ii];
                    xs.Add(0);
                    ys.Add(0);
                    counter++;
                    bool found1 = false;
                    for (int i = 0; i < model.Formules.Count; i++)
                    {
                        if(pName== model.Formules[i].Result.Name)
                        {
                            xs[counter] = model.Formules[i].Result.Value;
                            ys[counter] = model.Formules[i].Result.ExpandedUncertainty;
                            found1 = true;
                            break;
                        }
                        for (int j = 0; j < model.Formules[i].Parameters.Count; j++)
                        {
                            if (pName == model.Formules[i].Parameters[j].Name)
                            {
                                var inp = model.Formules[i].Parameters[j] as TypeInputParameter;
                                if (inp == null)
                                    continue;

                                xs[counter] = inp.Value;
                                ys[counter] = inp.StandardUncertainty*inp.Distribution.CoverageFactor;
                                found1 = true;
                                break;
                            }
                        }
                        if (found1)
                            break;
                    }
                    bool found2 = false;
                    for (int i = 0; i < model.Formules.Count; i++)
                    {
                        if (uName == model.Formules[i].Result.Name)
                        {
                            xs[counter] = model.Formules[i].Result.Value;
                            ys[counter] = model.Formules[i].Result.ExpandedUncertainty;
                            found2 = true;
                            break;
                        }
                        for (int j = 0; j < model.Formules[i].Parameters.Count; j++)
                        {
                            if (uName == model.Formules[i].Parameters[j].Name)
                            {
                                var inp = model.Formules[i].Parameters[j] as TypeInputParameter;
                                if (inp == null)
                                    continue;

                                xs[counter] = inp.Value;
                                ys[counter] = inp.StandardUncertainty * inp.Distribution.CoverageFactor;
                                found2 = true;
                                break;
                            }
                        }
                        if (found2)
                            break;
                    }
                    if (!found1)
                        throw new ArgumentException($"parameter with name '{pName}' was not found");
                    if (!found2)
                        throw new ArgumentException($"parameter with name '{uName}' was not found");
                }

                int n = xs.Count;

                double sumX = xs.Sum();
                double sumY = ys.Sum();
                double sumXY = xs.Zip(ys, (x, y) => x * y).Sum();
                double sumX2 = xs.Sum(x => x * x);
                if ((n * sumX2 - sumX * sumX) == 0)
                    return model;
                regression.Slope = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
                regression.Intercept = (sumY - regression.Slope * sumX) / n;

                string linestr = $"Y = {Math.Round(regression.Slope, 4)} X + {Math.Round(regression.Intercept, 4)}";
            }

            return model;
        }
    }
}
