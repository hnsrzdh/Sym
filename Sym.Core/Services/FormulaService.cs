using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sym.Core.Services
{
    public class FormulaService:IFormulaService
    {
        private readonly IParameterService _parameterService;

        public FormulaService(IParameterService parameterService)
        {
            _parameterService = parameterService;
        }

        public async Task<List<FormulaParameter>> ExtractParameters(Model model, Formula formula)
        {
            List<FormulaParameter> res=new List<FormulaParameter>();

            // Step 1: Split the formula into LHS and RHS
            string[] parts = formula.Value.Split('=');
            if (parts.Length != 2)
                throw new Exception("Invalid formula format. Ensure it includes '='.");

            //LHS
            string resultName = parts[0].Trim();
            FormulaParameter leftParameter = new FormulaParameter();
            leftParameter.Parameter = await _parameterService.GetParameterByName(model, resultName);
            leftParameter.Coefficient = 1;
            res.Add(leftParameter);

            //RHS
            string lhs = parts[1].Trim();
            string pattern = @"([+-]?\s*\d*\.?\d*)\s*\*?\s*([a-zA-Z_]\w*)";
            foreach (Match match in Regex.Matches(lhs, pattern))
            {
                string coefficientStr = match.Groups[1].Value.Replace(" ", ""); // Coefficient part
                string variable = match.Groups[2].Value.Trim(); // Variable part

                // Handle coefficient (default to 1 or -1 if omitted)
                double coefficient = 1;
                if (!string.IsNullOrEmpty(coefficientStr))
                {
                    if (coefficientStr == "+" || coefficientStr == "-")
                        coefficient = coefficientStr == "+" ? 1 : -1;
                    else
                        coefficient = double.Parse(coefficientStr);
                }
                FormulaParameter parameter = new FormulaParameter();
                parameter.Parameter = await _parameterService.GetParameterByName(model, variable);
                parameter.Coefficient = coefficient;
                res.Add(parameter);
            }

            return res;
        }
        public async Task<bool> IsParametersExist(List<FormulaParameter> formula, List<Parameter> calculatedParameters)
        {
            for (int i = 1; i < formula.Count; i++)
            {
                var type = await _parameterService.GetParameterData(formula[i].Parameter, "Type");
                if(type.Value=="InterimResult" && !calculatedParameters.Contains(formula[i].Parameter))
                {
                    return false;
                }
            }
            return true;
        }
        public async Task<Result> CalculateGUF(List<FormulaParameter> formula)
        {

            return new Result();

        }

    }
}
