using Microsoft.AspNetCore.Mvc;
using Sym.Api.DTOs;
using Sym.Core.Interfaces;
using Sym.Domain.Entities;

namespace Sym.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModelParameterController : ControllerBase
    {
        private readonly IModelParameterService _modelParameterService;

        public ModelParameterController(IModelParameterService modelParameterService)
        {
            _modelParameterService = modelParameterService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetParameterByIdAsync(string id)
        {
            var parameter = await _modelParameterService.GetParameterByIdAsync(id);
            if (parameter == null) return NotFound();
            return Ok(parameter);
        }

        [HttpPost]
        public async Task<IActionResult> AddParameterAsync([FromBody] ModelParameterDTO parameterDto)
        {
            var parameter = new ModelParameter
            {
                Id = parameterDto.Id,
                Name = parameterDto.Name,
                Description = parameterDto.Description
            };
            await _modelParameterService.AddParameterAsync(parameter);
            return CreatedAtAction(nameof(GetParameterByIdAsync), new { id = parameter.Id }, parameter);
        }
    }
}
