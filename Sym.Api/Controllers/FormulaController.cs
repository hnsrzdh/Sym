using Microsoft.AspNetCore.Mvc;
using Sym.Api.DTOs;
using Sym.Core.Interfaces;

namespace Sym.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModelFormulaController : ControllerBase
    {
        private readonly IModelFormulaService _modelFormulaService;

        public ModelFormulaController(IModelFormulaService modelFormulaService)
        {
            _modelFormulaService = modelFormulaService;
        }

        [HttpPost("calculate")]
        public async Task<IActionResult> CalculateFormulaAsync([FromBody] ModelFormulaCalculationDTO calculationDto)
        {
            var result = await _modelFormulaService.CalculateFormulaAsync(calculationDto.Formula, calculationDto.Parameters);
            return Ok(result);
        }
    }
}
