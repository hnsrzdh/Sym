using MathNet.Numerics.Distributions;
using NCalc;
using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Expression = NCalc.Expression;

namespace Sym.Core.Services
{
    public class FormulaService:IFormulaService
    {
        public FormulaService()
        {
        }

        public async Task<Formula> Evaluate(Formula formula)
        {
            Expression expression = new Expression(formula.Value.Split('=')[1]);
            expression.EvaluateFunction += (string name, FunctionArgs args) =>
            {
                if (name.ToLower() == "exp")
                {
                    double input = Convert.ToDouble(args.Parameters[0].Evaluate());
                    args.Result = Math.Exp(input);
                }
                else if (name.ToLower() == "sin")
                {
                    double input = Convert.ToDouble(args.Parameters[0].Evaluate());
                    args.Result = Math.Sin(input);
                }
                else if (name.ToLower() == "cos")
                {
                    double input = Convert.ToDouble(args.Parameters[0].Evaluate());
                    args.Result = Math.Cos(input);
                }
                else if (name.ToLower() == "abs")
                {
                    double input = Convert.ToDouble(args.Parameters[0].Evaluate());
                    args.Result = Math.Abs(input);
                }
                else if (name.ToLower() == "tan")
                {
                    double input = Convert.ToDouble(args.Parameters[0].Evaluate());
                    args.Result = Math.Tan(input);
                }
                else if (name.ToLower() == "log")
                {
                    double input = Convert.ToDouble(args.Parameters[0].Evaluate());
                    args.Result = Math.Log(input);
                }
                else if (name.ToLower() == "sqrt")
                {
                    double input = Convert.ToDouble(args.Parameters[0].Evaluate());
                    args.Result = Math.Sqrt(input);
                }
            };

            //find value
            for (int i = 0; i < formula.Parameters.Count; i++)
            {
                var inp = formula.Parameters[i];
                if (inp == null)
                    continue;
                expression.Parameters[inp.Name] = inp.Value;
            }
            formula.Result.Value = Convert.ToDouble(expression.Evaluate());

            //find derivations
            double[] partialDerivatives = new double[formula.Parameters.Count];
            double delta = 1e-2;
            for (int i = 0; i < formula.Parameters.Count; i++)
            {
                string pname=formula.Parameters[i].Name;
                for (int j = 0; j < formula.Parameters.Count; j++)
                {
                    var inp = formula.Parameters[i];
                    if (inp == null)
                        continue;
                    expression.Parameters[pname] = inp.Value;
                }
                double fOriginal = Convert.ToDouble(expression.Evaluate());
                expression.Parameters[pname] = (double)expression.Parameters[pname] + delta;
                double fPlus = Convert.ToDouble(expression.Evaluate());
                partialDerivatives[i] = (fPlus - fOriginal) / delta;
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
            double eDoFSumValue = 0;
            for (int i = 1; i < formula.Parameters.Count; i++)
            {
                var inp = formula.Parameters[i];

                if (inp.Value!=0)
                    eDoFSumValue = (Math.Pow(inp.UncertaintyContribution, 4) / inp.Value);
            }
            formula.Result.DoF = -1;
            if (eDoFSumValue != 0)
                formula.Result.DoF = Convert.ToInt32(Math.Pow(uncertaintySquared, 2) / eDoFSumValue);
            if (formula.Result.DoF > 100)
                formula.Result.DoF = -1;

            //find expanded uncertainy
            double alpha = 1 - 0.9545; // Significance level
            double coverageFactor = 2;
            if (formula.Result.DoF != -1)
                coverageFactor = StudentT.InvCDF(0, 1, formula.Result.DoF, 1 - alpha / 2);
            if (coverageFactor > 2)
                coverageFactor = 2;
            if (formula.Result.Distribution is not DistributionAutomatic)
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

            return formula;
        }
    }
}
