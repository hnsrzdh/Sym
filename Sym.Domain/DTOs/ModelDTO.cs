using Sym.Domain.Entities;

namespace Sym.Domain.DTOs
{
    public class ModelDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<ParameterDTO> Parameters { get; set; }
        public List<FormulaDTO> Formules { get; set; }
        public List<ResultDTO> Results { get; set; }
    }
}
