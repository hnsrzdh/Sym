using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Services
{
    public class ParameterService : IParameterService
    {
        public async Task<Parameter> GetParameterByName(Model model, string name)
        {
            var parameter = model.Parameters.FirstOrDefault(p => p.Name == name);
            if (parameter == null)
                throw new KeyNotFoundException($"Parameter with name '{name}' was not found.");
            return parameter;
        }

        public async Task<ParameterData> GetParameterData(Parameter parameter, string attribute)
        {
            var data = parameter.Data.Where(p => p.Name == attribute).FirstOrDefault();
            if (data == null)
                throw new Exception($"parameter {parameter.Name} doesn't have '{attribute}' attribute");
            return data;
        }
        public async Task<List<ParameterData>> GetAllParameterData(Parameter parameter, string attribute)
        {
            var data = parameter.Data.Where(p => p.Name == attribute).ToList();
            return data;
        }
        public async Task<string> GetDistributionType(Parameter parameter)
        {
            var type = await GetParameterData(parameter, "Type");
            if (type.Value == "TypeB")
            {
                var uncertaintyEstimate = await GetParameterData(parameter, "UncertaintyEstimate");
                if (uncertaintyEstimate.Value == "ExpandedUncertainty")
                {
                    return "Normal";
                }
                else if (uncertaintyEstimate.Value == "StandardUncertainty")
                {
                    return "Normal";
                }
                else if (uncertaintyEstimate.Value == "LimitOfError")
                {
                    return "Rectangular";
                }
                else if (uncertaintyEstimate.Value == "RelativeLimitOfError")
                {
                    var dist = await GetParameterData(parameter, "Distribution");
                    return dist.Value;
                }
                else if (uncertaintyEstimate.Value == "ProbabilityDistribution")
                {
                    var dist = await GetParameterData(parameter, "Distribution");
                    return dist.Value;
                }
            }
            else if (type.Value == "TypeA")
            {
                return "Normal";
            }
            else if (type.Value == "Result")
            {
                return "";
            }
            else if (type.Value == "InteriumResult")
            {
                return "";
            }
            else
            {
                throw new Exception($"parameter {parameter.Name} have invalid 'Type' value");
            }
            return "";
        }
        public async Task<string> GetDOF(Parameter parameter)
        {
            var type = await GetParameterData(parameter, "Type");
            if (type.Value == "TypeB")
            {
                return "Infinity";
            }
            else if (type.Value == "TypeA")
            {
                var values = await GetAllParameterData(parameter, "Observation");
                return (values.Count - 1).ToString();
            }
            else if (type.Value == "Result")
            {
                return "Infinity";
            }
            else if (type.Value == "InteriumResult")
            {
                return "Infinity";
            }
            else
            {
                throw new Exception($"parameter {parameter.Name} have invalid 'Type' value");
            }
        }
        public async Task<bool> AddStandardUncertainty(Parameter parameter, double value, string unit)
        {
            var standardUncertainty = parameter.Data.Where(p => p.Name == "StandardUncertainty").FirstOrDefault();
            if (standardUncertainty == null)
            {
                standardUncertainty = new ParameterData()
                {
                    Id = 0,
                    Name = "StandardUncertainty",
                    Unit = unit,
                    Value = value
                };
                parameter.Data.Add(standardUncertainty);
            }
            else
            {
                standardUncertainty.Value = value;
                standardUncertainty.Unit = unit;
            }
            return true;
        }
        public async Task<bool> AddDOF(Parameter parameter, int value)
        {
            var dof = parameter.Data.Where(p => p.Name == "DOF").FirstOrDefault();
            if (dof == null)
            {
                dof = new ParameterData()
                {
                    Id = 0,
                    Name = "DOF",
                    Unit = "",
                    Value = value
                };
                parameter.Data.Add(dof);
            }
            else
            {
                dof.Value = value;
                dof.Unit = "";
            }
            return true;
        }
        public async Task<bool> AddValue(Parameter parameter, double value, string unit)
        {
            var dof = parameter.Data.Where(p => p.Name == "Value").FirstOrDefault();
            if (dof == null)
            {
                dof = new ParameterData()
                {
                    Id = 0,
                    Name = "Value",
                    Unit = unit,
                    Value = value
                };
                parameter.Data.Add(dof);
            }
            else
            {
                dof.Value = value;
                dof.Unit = unit;
            }
            return true;
        }

    }
}
