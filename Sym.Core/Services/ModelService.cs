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
using Parameter = Sym.Domain.Entities.Parameter;

namespace Sym.Core.Services
{
    public class ModelService : IModelService
    {
        private readonly IParameterService _parameterService;
        private readonly IFormulaService _formulaService;

        public ModelService(IParameterService parameterService,IFormulaService formulaService)
        {
            _parameterService = parameterService;
            _formulaService = formulaService;
        }

        public async Task<bool> Validate(Model model)
        {
            foreach (var parameter in model.Parameters)
            {
                if (parameter.Name == "Budget")
                    continue;

                var type = await _parameterService.GetParameterData(parameter, "Type");
                if (type.Value == "TypeB")
                {
                    var Value = await _parameterService.GetParameterData(parameter, "Value");
                    var UncertaintyEstimate = await _parameterService.GetParameterData(parameter, "UncertaintyEstimate");
                    if (UncertaintyEstimate.Value == "ExpandedUncertainty")
                    {
                        var ExpandedUncertainty = await _parameterService.GetParameterData(parameter, "ExpandedUncertainty");
                        var CoverageProbability = await _parameterService.GetParameterData(parameter, "CoverageProbability");
                        var CoverageFactor = await _parameterService.GetParameterData(parameter, "CoverageFactor");
                        await _parameterService.AddStandardUncertainty(parameter, ExpandedUncertainty.Value / CoverageFactor.Value, type.Unit);
                        await _parameterService.AddDOF(parameter, -1);
                    }
                    else if (UncertaintyEstimate.Value == "StandardUncertainty")
                    {
                        var StandardUncertainty = await _parameterService.GetParameterData(parameter, "StandardUncertainty");
                        await _parameterService.AddStandardUncertainty(parameter, StandardUncertainty.Value, type.Unit);
                        await _parameterService.AddDOF(parameter, -1);
                    }
                    else if (UncertaintyEstimate.Value == "LimitOfError")
                    {
                        var LimitOfError = await _parameterService.GetParameterData(parameter, "LimitOfError");
                        await _parameterService.AddStandardUncertainty(parameter, LimitOfError.Value / Math.Sqrt(3), type.Unit);
                        await _parameterService.AddDOF(parameter, -1);
                    }
                    else if (UncertaintyEstimate.Value == "RelativeLimitOfError")
                    {
                        var distribution = await _parameterService.GetParameterData(parameter, "Distribution");
                        if (distribution.Value == "Normal")
                        {
                            var relStandardUncertainty = await _parameterService.GetParameterData(parameter, "RelativeStandardUncertainty");
                            var minStandardUncertainty = await _parameterService.GetParameterData(parameter, "MinimumStandardUncertainty");

                            double da = Math.Max(relStandardUncertainty.Value * Value.Value / 100.0, minStandardUncertainty.Value);
                            await _parameterService.AddStandardUncertainty(parameter, da, type.Unit);
                            await _parameterService.AddDOF(parameter, -1);
                        }
                        else if (distribution.Value == "Rectangular")
                        {
                            var relLimitOfError = await _parameterService.GetParameterData(parameter, "RelativeLimitOfError");
                            var minLimitOfError = await _parameterService.GetParameterData(parameter, "MinimumLimitOfError");
                            double da = Math.Max(relLimitOfError.Value * Value.Value / 100.0, minLimitOfError.Value);
                            await _parameterService.AddStandardUncertainty(parameter, da/Math.Sqrt(3), type.Unit);
                            await _parameterService.AddDOF(parameter, -1);
                        }
                        else if (distribution.Value == "Triangular")
                        {
                            var relLimitOfError = await _parameterService.GetParameterData(parameter, "RelativeLimitOfError");
                            var minLimitOfError = await _parameterService.GetParameterData(parameter, "MinimumLimitOfError");
                            double da = Math.Max(relLimitOfError.Value * Value.Value / 100.0, minLimitOfError.Value);
                            await _parameterService.AddStandardUncertainty(parameter, da / Math.Sqrt(6), type.Unit);
                            await _parameterService.AddDOF(parameter, -1);
                        }
                        else
                        {
                            throw new Exception($"parameter {parameter.Name} have invalid 'Distribution' value");
                        }
                    }
                    else if (UncertaintyEstimate.Value == "ProbabilityDistribution")
                    {
                        var Distribution = await _parameterService.GetParameterData(parameter, "Distribution");
                        if (Distribution.Value == "Normal")
                        {
                            var CoverageFactor = await _parameterService.GetParameterData(parameter, "CoverageFactor");
                            var CoverageProbability = await _parameterService.GetParameterData(parameter, "CoverageProbability");
                            var StandardUncertainty = await _parameterService.GetParameterData(parameter, "StandardUncertainty");

                            await _parameterService.AddStandardUncertainty(parameter, StandardUncertainty.Value, type.Unit);
                            await _parameterService.AddDOF(parameter, -1);
                        }
                        else if (Distribution.Value == "Rectangular")
                        {
                            var HalfWidthOfLimit = await _parameterService.GetParameterData(parameter, "HalfWidthOfLimit");
                            var RelativeErrorOfUncertainty = await _parameterService.GetParameterData(parameter, "RelativeErrorOfUncertainty");

                            double uu = HalfWidthOfLimit.Value / Math.Sqrt(3);
                            double du = RelativeErrorOfUncertainty.Value * uu / 100.0;
                            int dof = -1;
                            if (RelativeErrorOfUncertainty.Value > 0)
                                dof = (int)Math.Round(1.0/ (RelativeErrorOfUncertainty.Value* RelativeErrorOfUncertainty.Value / 10000.0)/2);
                            await _parameterService.AddStandardUncertainty(parameter, uu , type.Unit);
                            await _parameterService.AddDOF(parameter, dof);
                        }
                        else if (Distribution.Value == "Triangular")
                        {
                            var HalfWidthOfLimit = await _parameterService.GetParameterData(parameter, "HalfWidthOfLimit");
                            var RelativeErrorOfUncertainty = await _parameterService.GetParameterData(parameter, "RelativeErrorOfUncertainty");
                          
                            double uu = HalfWidthOfLimit.Value / Math.Sqrt(6);
                            double du = RelativeErrorOfUncertainty.Value * uu / 100.0;
                            int dof = -1;
                            if (RelativeErrorOfUncertainty.Value > 0)
                                dof = (int)Math.Round(1.0 / (RelativeErrorOfUncertainty.Value * RelativeErrorOfUncertainty.Value / 10000.0) / 2);
                            await _parameterService.AddStandardUncertainty(parameter, uu, type.Unit);
                            await _parameterService.AddDOF(parameter, dof);
                        }
                        else
                        {
                            throw new Exception($"parameter {parameter.Name} have invalid 'Distribution' value");
                        }
                    }
                    else
                    {
                        throw new Exception($"parameter {parameter.Name} have invalid 'UncertaintyEstimate' value");
                    }
                }
                else if (type.Value == "TypeA")
                {
                    var values = await _parameterService.GetAllParameterData(parameter, "Observation");
                    if (values.Count == 0)
                        throw new Exception($"parameter {parameter.Name} doesn't have any observation");

                    double sum = 0;
                    foreach (var val in values)
                    {
                        sum += val.Value;
                    }
                    double mean = sum / values.Count;
                    double sump = 0;
                    foreach (var val in values)
                    {
                        sump += Math.Pow(val.Value - mean, 2);
                    }

                    double stdiv = Math.Sqrt(sump / (values.Count - 1));
                    await _parameterService.AddStandardUncertainty(parameter, stdiv / Math.Sqrt(values.Count), type.Unit);
                    await _parameterService.AddValue(parameter, mean, type.Unit);
                    await _parameterService.AddDOF(parameter, values.Count - 1);
                }
                else if (type.Value == "Result")
                {
                    var probabilityDistribution = await _parameterService.GetParameterData(parameter, "ProbabilityDistribution");
                    if (probabilityDistribution.Value != "Automatic" &&
                        probabilityDistribution.Value != "Normal" &&
                        probabilityDistribution.Value != "Rectangular" &&
                        probabilityDistribution.Value != "Triangular" &&
                        probabilityDistribution.Value != "Trapezoidal")
                    {
                        throw new Exception($"parameter {parameter.Name} have invalid 'ProbabilityDistribution' value");
                    }
                    if(probabilityDistribution.Value == "Normal")
                    {
                        var coverageProbability = await _parameterService.GetParameterData(parameter, "CoverageProbability");
                        var coverageFactor = await _parameterService.GetParameterData(parameter, "CoverageFactor");
                    }
                    if (probabilityDistribution.Value == "Rectangular")
                    {
                        var coverageProbability = await _parameterService.GetParameterData(parameter, "CoverageProbability");
                    }
                    if (probabilityDistribution.Value == "Triangular")
                    {
                        var coverageProbability = await _parameterService.GetParameterData(parameter, "CoverageProbability");
                    }
                    if (probabilityDistribution.Value == "Trapezoidal")
                    {
                        var coverageProbability = await _parameterService.GetParameterData(parameter, "CoverageProbability");
                        var shapeFactor = await _parameterService.GetParameterData(parameter, "ShapeFactor");
                    }
                    var proofOfCapability = await _parameterService.GetParameterData(parameter, "ProofOfCapability");
                    if (proofOfCapability.Value == "True")
                    {
                        var tolerance = await _parameterService.GetParameterData(parameter, "Tolerance");
                        var capabilityIndex = await _parameterService.GetParameterData(parameter, "CapabilityIndex");
                        if(capabilityIndex.Value != "Cm" &&
                            capabilityIndex.Value != "TUR" &&
                            capabilityIndex.Value != "TAR" &&
                            capabilityIndex.Value != "Gmp" &&
                            capabilityIndex.Value != "Gms")
                            throw new Exception($"parameter {parameter.Name} have invalid 'CapabilityIndex' value");

                        var capabilitylimit = await _parameterService.GetParameterData(parameter, "Capabilitylimit");
                    }
                    var complianceAssessment = await _parameterService.GetParameterData(parameter, "ComplianceAssessment");
                    if (complianceAssessment.Value == "True")
                    {
                        var desicionRole = await _parameterService.GetParameterData(parameter, "DesicionRole");
                        if (desicionRole.Value != "StringentAcceptance-StringentRejection" &&
                            desicionRole.Value != "SimpleAcceptance-SimpleRejection" &&
                            desicionRole.Value != "StringentAcceptance-RelaxedRejection" &&
                            desicionRole.Value != "RelaxedAcceptance-StringentRejection" &&
                            desicionRole.Value != "StringentAcceptance-SimpleRejection" &&
                            desicionRole.Value != "SimpleAcceptance-StringentRejection")
                            throw new Exception($"parameter {parameter.Name} have invalid 'DesicionRole' value");

                        var typeOfTolerance = await _parameterService.GetParameterData(parameter, "TypeOfTolerance");
                        if (typeOfTolerance.Value != "TwoSided" &&
                         typeOfTolerance.Value != "UpperLimit" &&
                         typeOfTolerance.Value != "LowerLimit")
                            throw new Exception($"parameter {parameter.Name} have invalid 'TypeOfTolerance' value");

                        var lowerLimit = await _parameterService.GetParameterData(parameter, "LowerLimit");
                        var upperLimit = await _parameterService.GetParameterData(parameter, "UpperLimit");
                    }

                }
                else if (type.Value == "InterimResult")
                {
                }
                else
                {
                    throw new Exception($"parameter {parameter.Name} have invalid 'Type' value");
                }
            }
            return true;
        }

        public async Task<Model> CalculateGUF(Model model)
        {

            //order formules
            List<List<FormulaParameter>> formules= new List<List<FormulaParameter>>();
            for (int i = 0; i < model.Formules.Count; i++)
            {
                var fps =await _formulaService.ExtractParameters(model, model.Formules[i]);
                formules.Add(fps);
            }

            List<Parameter> calculatedParameters=new List<Parameter>();
            List<List<FormulaParameter>> sortedFormules = new List<List<FormulaParameter>>();
            while (formules.Count>0)
            {
                for (int i = formules.Count-1; i >=0; i--)
                {
                    var exist =await _formulaService.IsParametersExist(formules[i], calculatedParameters);
                    if (exist)
                    {
                        calculatedParameters.Add(formules[i][0].Parameter);
                        sortedFormules.Add(formules[i]);
                        formules.RemoveAt(i);
                    }
                }
            }

            model.Results.Clear();
            for (int i = 0; i < sortedFormules.Count; i++)
            {
                var resParameter = sortedFormules[i][0].Parameter;
                var type = await _parameterService.GetParameterData(sortedFormules[i][0].Parameter, "Type");
                if (type.Value == "Result")
                {
                    Result result=new Result();
                    result.Name = resParameter.Name;
                    result.ModelName= resParameter.ModelName;
                    result.Data = new List<ResultData>();

                    double suv = 0;
                    double qvalue = 0;
                    double edofSub = 0;
                    for (int j = 1; j < sortedFormules[i].Count; j++)
                    {
                        var stData = await _parameterService.GetParameterData(sortedFormules[i][j].Parameter, "StandardUncertainty");
                        var valueData = await _parameterService.GetParameterData(sortedFormules[i][j].Parameter, "Value");
                        var dofData = await _parameterService.GetParameterData(sortedFormules[i][j].Parameter, "DOF");

                        result.Data.Add(new ResultData
                        {
                            Quantity = sortedFormules[i][j].Parameter.Name,
                            Name = "Quantity",
                            Value = sortedFormules[i][j].Parameter.Name,
                            Unit = "",
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = sortedFormules[i][j].Parameter.Name,
                            Name = "Value",
                            Value = valueData.Value,
                            Unit = valueData.Unit,
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = sortedFormules[i][j].Parameter.Name,
                            Name = "StandardUncertainty",
                            Value = stData.Value,
                            Unit = stData.Unit,
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = sortedFormules[i][j].Parameter.Name,
                            Name = "Distribution",
                            Value =(await _parameterService.GetDistributionType(sortedFormules[i][j].Parameter)),
                            Unit = "",
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = sortedFormules[i][j].Parameter.Name,
                            Name = "DOF",
                            Value = dofData.Value,
                            Unit = "",
                        });
                        if (dofData.Value>0)
                        {
                            edofSub += (Math.Pow(stData.Value * sortedFormules[i][j].Coefficient, 4) / dofData.Value);
                        }
                        suv += Math.Pow(stData.Value * sortedFormules[i][j].Coefficient, 2);
                        qvalue += valueData.Value * sortedFormules[i][j].Coefficient;
                    }
                    suv=Math.Sqrt(suv);
                    for (int j = 1; j < sortedFormules[i].Count; j++)
                    {
                        var stData = await _parameterService.GetParameterData(sortedFormules[i][j].Parameter, "StandardUncertainty");
                        result.Data.Add(new ResultData
                        {
                            Quantity = sortedFormules[i][j].Parameter.Name,
                            Name = "SensitivityCoefficient",
                            Value = sortedFormules[i][j].Coefficient,
                            Unit = "",
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = sortedFormules[i][j].Parameter.Name,
                            Name = "UncertaintyContribution",
                            Value = stData.Value* sortedFormules[i][j].Coefficient,
                            Unit = "",
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = sortedFormules[i][j].Parameter.Name,
                            Name = "RelativeContribution",
                            Value = Math.Pow(stData.Value * sortedFormules[i][j].Coefficient,2)/ Math.Pow(suv, 2),
                            Unit = "",
                        });
                    }
                    result.Data.Add(new ResultData
                    {
                        Quantity = resParameter.Name,
                        Name = "Quantity",
                        Value = resParameter.Name,
                        Unit = "",
                    });
                    result.Data.Add(new ResultData
                    {
                        Quantity = resParameter.Name,
                        Name = "Value",
                        Value = qvalue,
                        Unit = type.Unit,
                    });
                    result.Data.Add(new ResultData
                    {
                        Quantity = resParameter.Name,
                        Name = "CombinationStandardUncertainty",
                        Value = suv,
                        Unit = type.Unit,
                    });

                    int edof = -1;
                    double edofUp = Math.Pow(suv, 4);
                    if (edofSub != 0)
                        edof = Convert.ToInt32(edofUp / edofSub);
                    if (edof > 100)
                        edof = -1;
                    result.Data.Add(new ResultData
                    {
                        Quantity = resParameter.Name,
                        Name = "EffectiveDOF",
                        Value = edof,
                        Unit = "",
                    });
                    result.Data.Add(new ResultData
                    {
                        Quantity = "Result",
                        Name = "Quantity",
                        Value = "Result",
                        Unit = "",
                    });
                    result.Data.Add(new ResultData
                    {
                        Quantity = "Result",
                        Name = "Value",
                        Value = qvalue,
                        Unit = type.Unit,
                    });
                    double alpha = 1 - 0.9545; // Significance level
                                               
                    
                    //find expanded uncertainty
                    double KValue = 2;
                    if (edof!=-1)
                        KValue = StudentT.InvCDF(0, 1, edof, 1 - alpha / 2);
                    if (KValue > 2)
                        KValue = 2;
                    var probabilityDistribution = await _parameterService.GetParameterData(sortedFormules[i][0].Parameter, "ProbabilityDistribution");
                    if (probabilityDistribution.Value == "Normal")
                    {
                        KValue = 2.0;
                    }
                    else if(probabilityDistribution.Value == "Rectangular")
                    {
                        KValue = 1.65;
                    }
                    else if (probabilityDistribution.Value == "Triangular")
                    {
                        KValue = 1.93;
                    }
                    else if (probabilityDistribution.Value == "Trapezoidal")
                    {
                        KValue = 1.90;
                    }
                    result.Data.Add(new ResultData
                    {
                        Quantity = "Result",
                        Name = "CoverageFactor",
                        Value = KValue,
                        Unit = type.Unit,
                    });
                    result.Data.Add(new ResultData
                    {
                        Quantity = "Result",
                        Name = "ExpandedUncertainty",
                        Value = suv*KValue,
                        Unit = type.Unit,
                    });

                    double kNormal = 2.000; 
                    double kRectangular = 1.65; 
                    double kTriangular = 1.93; 
                    double kTrapezoidal = (kRectangular + kTriangular) / 2.0;

                    // Find the closest match
                    var differences = new (string Distribution, double Difference)[]
                    {
                        ("Normal", Math.Abs(KValue - kNormal)),
                        ("Rectangular", Math.Abs(KValue - kRectangular)),
                        ("Triangular", Math.Abs(KValue - kTriangular)),
                        ("Trapezoidal", Math.Abs(KValue - kTrapezoidal))
                    };
                    var bestFit = differences[0];
                    foreach (var dist in differences)
                    {
                        if (dist.Difference < bestFit.Difference)
                        {
                            bestFit = dist;
                        }
                    }
                    result.Data.Add(new ResultData
                    {
                        Quantity = "Result",
                        Name = "Distribution",
                        Value = bestFit.Distribution,
                        Unit = "",
                    });

                    //find capability proof
                    var proofOfCapability =await _parameterService.GetParameterData(resParameter, "ProofOfCapability");
                    if (proofOfCapability.Value == "True")
                    {
                        var tolerance = await _parameterService.GetParameterData(resParameter, "Tolerance");
                        var capabilityIndex = await _parameterService.GetParameterData(resParameter, "CapabilityIndex");
                        var capabilitylimit = await _parameterService.GetParameterData(resParameter, "Capabilitylimit");

                        double indexValue = 0;
                        double limitValue = 0;
                        bool accept = false;
                        if (capabilityIndex.Value == "Cm")
                        {
                            indexValue = tolerance.Value / (2 * suv * KValue);
                            limitValue = capabilitylimit.Value;
                            if (indexValue >= limitValue)
                                accept = true;
                        }
                        else if (capabilityIndex.Value == "TUR")
                        {
                            indexValue = tolerance.Value / (2 * suv * KValue);
                            limitValue = capabilitylimit.Value;
                            if (indexValue >= limitValue)
                                accept = true;
                        }
                        else if (capabilityIndex.Value == "TAR")
                        {
                            indexValue = tolerance.Value / (2 * suv * KValue);
                            limitValue = capabilitylimit.Value;
                            if (indexValue >= limitValue)
                                accept = true;
                        }
                        else if (capabilityIndex.Value == "Gmp")
                        {
                            indexValue = 100 * (2 * suv * KValue) / tolerance.Value;
                            limitValue = capabilitylimit.Value;
                            if (indexValue <= limitValue)
                                accept = true;
                        }
                        else if (capabilityIndex.Value == "Gms")
                        {
                            indexValue = 100 * (2 * suv * KValue) / tolerance.Value;
                            limitValue = capabilitylimit.Value;
                            if (indexValue <= limitValue)
                                accept = true;
                        }

                        result.Data.Add(new ResultData
                        {
                            Quantity = "Capability",
                            Name = "Capability",
                            Value = accept ? "Yes" : "No",
                            Unit = "",
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = "Capability",
                            Name = "IndexName",
                            Value = capabilityIndex.Value,
                            Unit = "",
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = "Capability",
                            Name = "Index",
                            Value = indexValue,
                            Unit = capabilitylimit.Unit,
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = "Capability",
                            Name = "LimitValue",
                            Value = limitValue,
                            Unit = capabilitylimit.Unit,
                        });
                    }

                    //find capability proof
                    var complianceAssessment = await _parameterService.GetParameterData(resParameter, "ComplianceAssessment");
                    if (complianceAssessment.Value == "True")
                    {
                        var desicionRole = await _parameterService.GetParameterData(resParameter, "DesicionRole");
                        var typeOfTolerance = await _parameterService.GetParameterData(resParameter, "TypeOfTolerance");
                        var lowerLimit = await _parameterService.GetParameterData(resParameter, "LowerLimit");
                        var upperLimit = await _parameterService.GetParameterData(resParameter, "UpperLimit");


                        result.Data.Add(new ResultData
                        {
                            Quantity = "Compliance",
                            Name = "Value",
                            Value = qvalue,
                            Unit = type.Unit,
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = "Compliance",
                            Name = "LowerLimit",
                            Value = lowerLimit.Value,
                            Unit = type.Unit,
                        });
                        result.Data.Add(new ResultData
                        {
                            Quantity = "Compliance",
                            Name = "UpperLimit",
                            Value = upperLimit.Value,
                            Unit = type.Unit,
                        });

                        if (typeOfTolerance.Value == "TwoSided")
                        {
                            var acceptance = desicionRole.Value.Split('-')[0];
                            double acceptanceLowerValue = lowerLimit.Value;
                            double acceptanceUpperValue = upperLimit.Value;
                            if(acceptance== "StringentAcceptance")
                            {
                                acceptanceLowerValue = lowerLimit.Value + suv * KValue;
                                acceptanceUpperValue = upperLimit.Value - suv * KValue;
                            }
                            else if(acceptance == "RelaxedAcceptance")
                            {
                                acceptanceLowerValue = lowerLimit.Value - suv * KValue;
                                acceptanceUpperValue = upperLimit.Value + suv * KValue;
                            }
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "AcceptanceLowerLimit",
                                Value = acceptanceLowerValue,
                                Unit = type.Unit,
                            });
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "AcceptanceUpperLimit",
                                Value = acceptanceUpperValue,
                                Unit = type.Unit,
                            });

                            var rejection = desicionRole.Value.Split('-')[1];
                            double rejectionLowerValue = lowerLimit.Value;
                            double rejectionUpperValue = upperLimit.Value;
                            if (rejection == "StringentRejection")
                            {
                                rejectionLowerValue = lowerLimit.Value - suv * KValue;
                                rejectionUpperValue = upperLimit.Value + suv * KValue;
                            }
                            else if (rejection == "RelaxedRejection")
                            {
                                rejectionLowerValue = lowerLimit.Value + suv * KValue;
                                rejectionUpperValue = upperLimit.Value - suv * KValue;
                            }
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "RejectionLowerLimit",
                                Value = acceptanceLowerValue,
                                Unit = type.Unit,
                            });
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "RejectionUpperLimit",
                                Value = acceptanceUpperValue,
                                Unit = type.Unit,
                            });


                            bool accept = false;
                            double insideP = 100;
                            double outsideP = 0;
                            if(suv==0)
                            {
                                if (qvalue >= acceptanceLowerValue && qvalue <= acceptanceUpperValue)
                                    accept = true;
                                if(accept)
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
                                double zl = (lowerLimit.Value - qvalue) / suv;
                                double zu = (upperLimit.Value - qvalue) / suv;
                                if (bestFit.Distribution == "Normal")
                                {
                                    insideP = (Normal.CDF(0, 1, zu) - Normal.CDF(0, 1, zl)) * 100;
                                    outsideP = 100 - insideP;
                                }
                            }
                            if (insideP >= 51)
                                accept = true;
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "InsideProbability",
                                Value = insideP,
                                Unit = "",
                            });
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "OutsideProbability",
                                Value = outsideP,
                                Unit = "",
                            });
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "Compliance",
                                Value = accept ? "Yes" : "No",
                                Unit = "",
                            });
                        }
                        else if (typeOfTolerance.Value == "UpperLimit")
                        {
                            var acceptance = desicionRole.Value.Split('-')[0];
                            double acceptanceUpperValue = upperLimit.Value;
                            if (acceptance == "StringentAcceptance")
                            {
                                acceptanceUpperValue = upperLimit.Value - suv * KValue;
                            }
                            else if (acceptance == "RelaxedAcceptance")
                            {
                                acceptanceUpperValue = upperLimit.Value + suv * KValue;
                            }
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "AcceptanceUpperLimit",
                                Value = acceptanceUpperValue,
                                Unit = type.Unit,
                            });

                            var rejection = desicionRole.Value.Split('-')[1];
                            double rejectionUpperValue = upperLimit.Value;
                            if (rejection == "StringentRejection")
                            {
                                rejectionUpperValue = upperLimit.Value + suv * KValue;
                            }
                            else if (rejection == "RelaxedRejection")
                            {
                                rejectionUpperValue = upperLimit.Value - suv * KValue;
                            }
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "RejectionUpperLimit",
                                Value = acceptanceUpperValue,
                                Unit = type.Unit,
                            });


                            bool accept = false;
                            double insideP = 100;
                            double outsideP = 0;
                            if (suv == 0)
                            {
                                if (qvalue <= acceptanceUpperValue)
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
                                double zu = (upperLimit.Value - qvalue) / suv;
                                if (bestFit.Distribution == "Normal")
                                {
                                    insideP = (Normal.CDF(0, 1, zu)) * 100;
                                    outsideP = 100 - insideP;
                                }
                            }
                            if (insideP >= 51)
                                accept = true;
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "InsideProbability",
                                Value = insideP,
                                Unit = "",
                            });
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "OutsideProbability",
                                Value = outsideP,
                                Unit = "",
                            });
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "Compliance",
                                Value = accept ? "Yes" : "No",
                                Unit = "",
                            });
                        }
                        else if (typeOfTolerance.Value == "LowerLimit")
                        {
                            var acceptance = desicionRole.Value.Split('-')[0];
                            double acceptanceLowerValue = lowerLimit.Value;
                            if (acceptance == "StringentAcceptance")
                            {
                                acceptanceLowerValue = lowerLimit.Value + suv * KValue;
                            }
                            else if (acceptance == "RelaxedAcceptance")
                            {
                                acceptanceLowerValue = lowerLimit.Value - suv * KValue;
                            }
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "AcceptanceLowerLimit",
                                Value = acceptanceLowerValue,
                                Unit = type.Unit,
                            });

                            var rejection = desicionRole.Value.Split('-')[1];
                            double rejectionLowerValue = lowerLimit.Value;
                            if (rejection == "StringentRejection")
                            {
                                rejectionLowerValue = lowerLimit.Value - suv * KValue;
                            }
                            else if (rejection == "RelaxedRejection")
                            {
                                rejectionLowerValue = lowerLimit.Value + suv * KValue;
                            }
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "RejectionLowerLimit",
                                Value = acceptanceLowerValue,
                                Unit = type.Unit,
                            });

                            bool accept = false;
                            double insideP = 100;
                            double outsideP = 0;
                            if (suv == 0)
                            {
                                if (qvalue >= acceptanceLowerValue)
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
                                double zl = (lowerLimit.Value - qvalue) / suv;
                                if (bestFit.Distribution == "Normal")
                                {
                                    insideP = (1 - Normal.CDF(0, 1, zl)) * 100;
                                    outsideP = 100 - insideP;
                                }
                            }

                            if (insideP >= 51)
                                accept = true;
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "InsideProbability",
                                Value = insideP,
                                Unit = "",
                            });
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "OutsideProbability",
                                Value = outsideP,
                                Unit = "",
                            });
                            result.Data.Add(new ResultData
                            {
                                Quantity = "Compliance",
                                Name = "Compliance",
                                Value = accept ? "Yes" : "No",
                                Unit = "",
                            });
                        }

                    }


                    model.Results.Add(result);
                }
            }


            return model;
        }

        public async Task<Model> CalculateBudget(Model model)
        {
            Parameter budgetParameter = null;
            for (int i = 0; i < model.Parameters.Count; i++)
            {
                if (model.Parameters[i].Name == "Budget")
                {
                    budgetParameter = model.Parameters[i];
                    break;
                }
            }
            if(budgetParameter==null)
                return model;

            List<double> xs = new List<double>();
            List<double> ys = new List<double>();
            foreach (var data in budgetParameter.Data)
            {

                foreach (var res in model.Results)
                {
                    if (res.Name == data.Name)
                    {
                        var eu = res.Data.Where(p => p.Name == "ExpandedUncertainty").FirstOrDefault();
                        if (eu == null)
                            throw new Exception($"there is not any 'ExpandedUncertainty' in the '{res.Name}'");
                        ys.Add(eu.Value);
                        var vl = res.Data.Where(p => p.Name == "Value" && p.Quantity=="Result").FirstOrDefault();
                        if (vl == null)
                            throw new Exception($"there is not any 'Value' in the '{res.Name}'");
                        xs.Add(vl.Value);
                    }
                }
            }

            if (xs.Count != ys.Count || xs.Count == 0)
            {
                throw new ArgumentException("Input lists must have the same non-zero length.");
            }

            int n = xs.Count;

            double sumX = xs.Sum();
            double sumY = ys.Sum();
            double sumXY = xs.Zip(ys, (x, y) => x * y).Sum();
            double sumX2 = xs.Sum(x => x * x);
            if ((n * sumX2 - sumX * sumX) == 0)
                return model;
            double slope = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
            double intercept = (sumY - slope * sumX) / n;

            string linestr = $"Y={Math.Round(slope, 4)}X+{Math.Round(intercept, 4)}";

            Result result = new Result();
            result.Name = "Budget";
            result.ModelName = model.Name;
            result.Data = new List<ResultData>()
            {
                new ResultData()
                {
                    Name="LineEquation",
                    Quantity="Budget",
                    Unit="",
                    Value=linestr,
                }
            };
            model.Results.Add(result);
            return model;
        }
    }
}
