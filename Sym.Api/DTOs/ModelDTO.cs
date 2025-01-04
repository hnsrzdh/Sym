using Sym.Domain.Entities;

namespace Sym.Api.DTOs
{
    public class ModelDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<ModelParameterDTO> Parameters { get; set; }
        public List<ModelFormulaDTO> Formula { get; set; }
    }
}
