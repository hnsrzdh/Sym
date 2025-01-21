using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Infrastructure.Data
{
    public static class Utilities
    {
        public static string GetVauleType(object value)
        {
            if (value.GetType() == typeof(string))
            {
                return "string";
            }
            else if (value.GetType() == typeof(int))
            {
                return "int";
            }
            else if (value.GetType() == typeof(double))
            {
                return "double";
            }
            else
            {
                return "string";
            }
        }
        public static dynamic GetVauleByType(string value, string type)
        {
            if (value == null)
                return "";
            if (type == "string")
            {
                return value;
            }
            if (type == "int")
            {
                return Convert.ToInt32(value);
            }
            if (type == "double")
            {
                return Convert.ToDouble(value);
            }
            else
            {
                return value;
            }
        }
    }
}
