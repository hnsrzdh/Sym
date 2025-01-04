namespace Sym.Api.DTOs
{
    public class ModelFormulaCalculationDTO
    {
        public string Formula { get; set; }
        public Dictionary<string, dynamic> Parameters { get; set; }
    }
}
