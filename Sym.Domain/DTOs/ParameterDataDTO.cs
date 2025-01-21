using Sym.Domain.Entities;

namespace Sym.Domain.DTOs
{
    public class ParameterDataDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }
        public string Value { get; set; }

        public int ParameterId {  get; set; }
    }
}
