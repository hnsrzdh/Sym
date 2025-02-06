using AutoMapper;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Statistics;
using org.mariuszgromada.math.mxparser;
using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Expression = org.mariuszgromada.math.mxparser.Expression;

namespace Sym.Core.UseCases
{
    public class FormulaUseCase:IFormulaUseCase
    {
        public FormulaUseCase()
        {
        }

        public async Task<Formula> Evaluate(Formula formula)
        {
            string expressionString = formula.Value.Split('=')[1];
            for (int i = 0; i < formula.SubValues.Count; i++)
            {
                string sub1 = formula.SubValues[i].Split('=')[0].Trim(); 
                string sub2 = formula.SubValues[i].Split('=')[1].Trim();
                expressionString = expressionString.Replace(sub1, sub2);
            }
            for (int i = 0; i < formula.SubValues.Count; i++)
            {
                string sub1 = formula.SubValues[i].Split('=')[0].Trim();
                string sub2 = formula.SubValues[i].Split('=')[1].Trim();
                expressionString = expressionString.Replace(sub1, sub2);
            }


            Dictionary<string, Argument >  arguments=new Dictionary<string, Argument>();
            //find value
            for (int i = 0; i < formula.Parameters.Count; i++)
            {
                var inp = formula.Parameters[i];
                if (inp == null)
                    continue;
                arguments.Add(inp.Name,new Argument(inp.Name,inp.Value));
            }
            Expression expression = new Expression(expressionString, arguments.Values.ToArray());
            formula.Result.Value = expression.calculate();

            //find derivations
            double[] partialDerivatives = new double[formula.Parameters.Count];
            double delta = 1e-4;
            for (int i = 0; i < formula.Parameters.Count; i++)
            {
                arguments[formula.Parameters[i].Name] = new Argument(formula.Parameters[i].Name, formula.Parameters[i].Value + delta);
                expression = new Expression(expressionString, arguments.Values.ToArray());
                double fPlus = expression.calculate();
                partialDerivatives[i] = (fPlus - formula.Result.Value) / delta;
                arguments[formula.Parameters[i].Name] = new Argument(formula.Parameters[i].Name, formula.Parameters[i].Value);
            }

            //find standard uncertainty
            double uncertaintySquared = 0.0;
            for (int i = 0; i < formula.Parameters.Count; i++)
            {
                var inp = formula.Parameters[i];
                if(inp is TypeA)
                {
                    inp.SensitivityCoeff = 0;
                }
                else
                {
                    inp.SensitivityCoeff = partialDerivatives[i];
                }
                inp.UncertaintyContribution = partialDerivatives[i] * inp.StandardUncertainty;
                uncertaintySquared += Math.Pow(inp.UncertaintyContribution, 2);
            }
            formula.Result.StandardUncertainty = Math.Sqrt(uncertaintySquared);
            for (int i = 0; i < formula.Parameters.Count; i++)
            {
                var inp = formula.Parameters[i];

                inp.RelativeContribution =Math.Pow( inp.UncertaintyContribution/ formula.Result.StandardUncertainty, 2) * 100.0 ;
            }

            //find effective DoF
            double coverageFactor = 2;
            if (formula.Result.Distribution is DistributionAutomatic)
            {
                double eDoFSumValue = 0;
                for (int i = 1; i < formula.Parameters.Count; i++)
                {
                    var inp = formula.Parameters[i];

                    if (inp.Value != 0)
                        eDoFSumValue = (Math.Pow(inp.UncertaintyContribution, 4) / inp.Value);
                }
                formula.Result.DoF = -1;
                if (eDoFSumValue != 0)
                {
                    try
                    {
                        formula.Result.DoF = Convert.ToInt32(Math.Pow(uncertaintySquared, 2) / eDoFSumValue);
                    }
                    catch
                    {
                        formula.Result.DoF = -1;
                    }
                }
                if (formula.Result.DoF > 100)
                    formula.Result.DoF = -1;

                //find expanded uncertainy
                double alpha = 1 - 0.9545; // Significance level
                if (formula.Result.DoF != -1)
                    coverageFactor = StudentT.InvCDF(0, 1, formula.Result.DoF, 1 - alpha / 2);
                if (coverageFactor > 2)
                    coverageFactor = 2;
            }
            else
                coverageFactor = formula.Result.Distribution.CoverageFactor;

            formula.Result.ExpandedUncertainty = formula.Result.StandardUncertainty * coverageFactor;

            //find best distribution
            if (coverageFactor > 1.96)
                formula.Result.ResultDistribution =new DistributionNormal();
            else if (coverageFactor > 1.91)
                formula.Result.ResultDistribution = new DistributionRectangular();
            else if (coverageFactor > 1.67)
                formula.Result.ResultDistribution = new DistributionTrapezoidal();
            else
                formula.Result.ResultDistribution = new DistributionTriangular();
            formula.Result.ResultDistribution.CoverageFactor = coverageFactor;

            //proof af capability
            if (formula.Result.CapabilityProof.Enabled)
            {
                var cp = formula.Result.CapabilityProof;
                cp.Index = cp.Tolerance / (2 * formula.Result.StandardUncertainty * coverageFactor);
                if (cp.Index >= formula.Result.CapabilityProof.Limit)
                    cp.Acceptance = true;
                else
                    cp.Acceptance = false;
            }
            if (formula.Result.ComplianceAssessment.Enabled)
            {
                var cp = formula.Result.ComplianceAssessment;

                cp.Value = formula.Result.Value;
                cp.ValueUpperLimit = cp.Value + formula.Result.ExpandedUncertainty;
                cp.ValueLowerLimit = cp.Value - formula.Result.ExpandedUncertainty;

                var acceptanceString = cp.DecisionRole.ToString().Split('_')[0];
                cp.AcceptanceLowerLimit= cp.LowerLimit;
                cp.AcceptanceUpperLimit = cp.UpperLimit;
                if (acceptanceString == "StringentAcceptance")
                {
                    cp.AcceptanceLowerLimit = cp.LowerLimit + formula.Result.StandardUncertainty * coverageFactor;
                    cp.AcceptanceUpperLimit = cp.UpperLimit - formula.Result.StandardUncertainty * coverageFactor;
                }
                else if (acceptanceString == "RelaxedAcceptance")
                {
                    cp.AcceptanceLowerLimit = cp.LowerLimit - formula.Result.StandardUncertainty * coverageFactor;
                    cp.AcceptanceUpperLimit = cp.UpperLimit + formula.Result.StandardUncertainty * coverageFactor;
                }

                var rejectionString = cp.DecisionRole.ToString().Split('_')[1];
                cp.RejectionLowerLimit = cp.LowerLimit;
                cp.RejectionUpperLimit = cp.UpperLimit;
                if (rejectionString == "StringentRejection")
                {
                    cp.RejectionLowerLimit = cp.LowerLimit - formula.Result.StandardUncertainty * coverageFactor;
                    cp.RejectionUpperLimit = cp.UpperLimit + formula.Result.StandardUncertainty * coverageFactor;
                }
                else if (rejectionString == "RelaxedRejection")
                {
                    cp.RejectionLowerLimit = cp.LowerLimit + formula.Result.StandardUncertainty * coverageFactor;
                    cp.RejectionUpperLimit = cp.UpperLimit - formula.Result.StandardUncertainty * coverageFactor;
                }

                bool accept = false;
                double insideP = 100;
                double outsideP = 0;
                if (formula.Result.StandardUncertainty == 0)
                {
                    if ((!cp.EnableLowerLimit || cp.Value >= cp.AcceptanceLowerLimit) && 
                        (!cp.EnableUpperLimit || cp.Value <= cp.AcceptanceUpperLimit))
                        accept = true;
                    if (accept)
                    {
                        insideP = 100;
                        outsideP = 0;
                    }
                    else
                    {
                        outsideP = 100;
                        insideP = 0;
                    }
                }
                else
                {
                    double zl = (cp.LowerLimit - cp.Value) / formula.Result.StandardUncertainty;
                    double zu = (cp.UpperLimit - cp.Value) / formula.Result.StandardUncertainty;
                    if (formula.Result.ResultDistribution is DistributionNormal)
                    {
                        double lowerZ = 0;
                        if (cp.EnableLowerLimit)
                            lowerZ = Normal.CDF(0, 1, zl);
                        double upperZ = 1;
                        if (cp.EnableUpperLimit)
                            upperZ = Normal.CDF(0, 1, zu);

                        insideP = (upperZ - lowerZ) * 100;
                        outsideP = 100 - insideP;
                    }
                }
                if (insideP >= 51)
                    accept = true;

                cp.InsideProbability = insideP;
                cp.OutsideProbability= outsideP;
                cp.Acceptance = accept;
            }

            formula =await MonteCarlo(formula);
            return formula;
        }
        public async Task<Formula> MonteCarlo(Formula formula)
        {
            if (!formula.MonteCarloSimulation.Enabled)
                return formula;

            Random random = new Random();
            Dictionary<string, IContinuousDistribution> dists=new Dictionary<string, IContinuousDistribution>();
            foreach (var inp in formula.Parameters)
            {
                if(inp is TypeA ||
                    inp is TypeBExpandedUncertainty ||
                    inp is TypeBStandardUncertainty || 
                    inp is TypeBNormalProbabilityDistribution || 
                    inp is TypeBNormalRelativeLimitOfError)
                {
                    var cd = new Normal(inp.Value, inp.StandardUncertainty, random);
                    dists.Add(inp.Name, cd);
                }
                else if (inp is TypeBLimitOfError)
                {
                    var pp = inp as TypeBLimitOfError;
                    var cd = new ContinuousUniform(pp.Value-pp.LimitOfError, pp.Value+pp.LimitOfError, random);
                    dists.Add(inp.Name, cd);

                }
                else if (inp is TypeBRectangularRelativeLimitOfError)
                {
                    var pp = inp as TypeBRectangularRelativeLimitOfError;
                    var lof = Math.Min(pp.MinimumLimitOfError, pp.Value * pp.RelativeLimitOfError / 100.0);
                    var cd = new ContinuousUniform(pp.Value - lof, pp.Value + lof, random);
                    dists.Add(inp.Name, cd);
                }
                else if (inp is TypeBRectangularProbabilityDistribution)
                {
                    var pp = inp as TypeBRectangularProbabilityDistribution;
                    var cd = new ContinuousUniform(pp.Value - pp.HalfWidthOfLimit, pp.Value + pp.HalfWidthOfLimit, random);
                    dists.Add(inp.Name, cd);
                }
                else if (inp is TypeBTriangularRelativeLimitOfError)
                {
                    var pp = inp as TypeBTriangularRelativeLimitOfError;
                    var lof = Math.Min(pp.MinimumLimitOfError, pp.Value * pp.RelativeLimitOfError / 100.0);
                    var cd = new Triangular(pp.Value - lof, pp.Value + lof, pp.Value, random);
                    dists.Add(inp.Name, cd);
                }
                else if (inp is TypeBTriangularProbabilityDistribution)
                {
                    var pp = inp as TypeBTriangularProbabilityDistribution;
                    var cd = new Triangular(pp.Value - pp.HalfWidthOfLimit, pp.Value + pp.HalfWidthOfLimit, pp.Value, random);
                    dists.Add(inp.Name, cd);
                }

            }


            string expressionString = formula.Value.Split('=')[1];
            for (int i = 0; i < formula.SubValues.Count; i++)
            {
                string sub1 = formula.SubValues[i].Split('=')[0].Trim();
                string sub2 = formula.SubValues[i].Split('=')[1].Trim();
                expressionString = expressionString.Replace(sub1, sub2);
            }
            for (int i = 0; i < formula.SubValues.Count; i++)
            {
                string sub1 = formula.SubValues[i].Split('=')[0].Trim();
                string sub2 = formula.SubValues[i].Split('=')[1].Trim();
                expressionString = expressionString.Replace(sub1, sub2);
            }


            Argument[] arguments = new Argument[formula.Parameters.Count];
            for (int ii = 0; ii < formula.Parameters.Count; ii++)
            {
                string name = formula.Parameters[ii].Name;
                arguments[ii] = new Argument(name, 0);
            }
            Expression expression = new Expression(expressionString, arguments);

            double[] results = new double[formula.MonteCarloSimulation.NumSamples];

            for (int i = 0; i < formula.MonteCarloSimulation.NumSamples; i++)
            {
                for (int ii = 0; ii < formula.Parameters.Count; ii++)
                {
                    string name = formula.Parameters[ii].Name;
                    double value = dists[name].Sample();
                    expression.setArgumentValue(name, value);
                }
                results[i] = expression.calculate();
            }

            results = results.Order().ToArray();

            formula.MonteCarloSimulation.CoverageFactor = 2;
            formula.MonteCarloSimulation.Value = formula.Result.Value;
            formula.MonteCarloSimulation.Mean = results.Average();
            formula.MonteCarloSimulation.StandardDeviation = Math.Sqrt(results.Sum(v => Math.Pow(v - formula.MonteCarloSimulation.Mean, 2)) / (formula.MonteCarloSimulation.NumSamples - 1));
            formula.MonteCarloSimulation.StandardUncertainy = formula.MonteCarloSimulation.StandardDeviation;
            formula.MonteCarloSimulation.ExpandedUncertainy = formula.MonteCarloSimulation.StandardUncertainy * formula.MonteCarloSimulation.CoverageFactor;
            formula.MonteCarloSimulation.CoverageMin = formula.MonteCarloSimulation.Value - formula.MonteCarloSimulation.ExpandedUncertainy;
            formula.MonteCarloSimulation.CoverageMax = formula.MonteCarloSimulation.Value + formula.MonteCarloSimulation.ExpandedUncertainy;
            if (formula.Result.CapabilityProof.Enabled)
            {
                var cp = formula.Result.CapabilityProof;
                formula.MonteCarloSimulation.CapabilityIndex = cp.Tolerance / (2 * formula.MonteCarloSimulation.StandardUncertainy * formula.MonteCarloSimulation.CoverageFactor);
                formula.MonteCarloSimulation.CapabilityLimit = formula.Result.CapabilityProof.Limit;
                if (formula.MonteCarloSimulation.CapabilityIndex >= formula.MonteCarloSimulation.CapabilityLimit)
                    cp.Acceptance = true;
                else
                    cp.Acceptance = false;
            }
            if (formula.Result.ComplianceAssessment.Enabled)
            {
                double lower = formula.Result.ComplianceAssessment.AcceptanceLowerLimit;
                double upper = formula.Result.ComplianceAssessment.AcceptanceUpperLimit;
                int ntrue = results.Sum(v => (v >= lower && v <= upper) ? 1 : 0);
                formula.MonteCarloSimulation.CompliancePInside = 100.0 * ntrue / formula.MonteCarloSimulation.NumSamples;
                formula.MonteCarloSimulation.CompliancePOutside = 100 - formula.MonteCarloSimulation.CompliancePInside;
                if (formula.MonteCarloSimulation.CompliancePInside >= 51)
                    formula.MonteCarloSimulation.ComplianceAccept = true;
                else
                    formula.MonteCarloSimulation.ComplianceAccept = false;

            }
            formula.MonteCarloSimulation.Minimum = results.Minimum();
            formula.MonteCarloSimulation.Maximum = results.Maximum();
            formula.MonteCarloSimulation.Frequencies = new List<double>();
            double dx = (formula.MonteCarloSimulation.Maximum - formula.MonteCarloSimulation.Minimum) / 100.0;
            formula.MonteCarloSimulation.Values = new List<double>();
            double curx = formula.MonteCarloSimulation.Minimum;
            while(curx< formula.MonteCarloSimulation.Maximum)
            {
                formula.MonteCarloSimulation.Values.Add(Math.Round(curx + dx / 2,4));
                double ntrue = results.Sum(v => (v >= curx && v < (curx + dx)) ? 1.0 : 0);
                formula.MonteCarloSimulation.Frequencies.Add(Math.Round(ntrue / formula.MonteCarloSimulation.NumSamples,4));
                curx += dx;
            }


            return formula;
        }
    }
}
