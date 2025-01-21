using Sym.Domain.Entities;

namespace Sym.Domain.DTOs
{
    public class FormulaDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }

        public string ModelName {  get; set; }
    }
}
