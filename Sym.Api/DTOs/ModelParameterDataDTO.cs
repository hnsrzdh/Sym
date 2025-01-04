using Sym.Domain.Entities;

namespace Sym.Api.DTOs
{
    public class ModelParameterDataDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public dynamic Value { get; set; }
    }
}
