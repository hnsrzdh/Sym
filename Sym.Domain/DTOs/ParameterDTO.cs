using Sym.Domain.Entities;

namespace Sym.Domain.DTOs
{
    public class ParameterDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<ParameterDataDTO> Data { get; set; }

        public string ModelName { get; set; }

    }
}