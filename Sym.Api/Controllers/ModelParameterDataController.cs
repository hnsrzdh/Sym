using Microsoft.AspNetCore.Mvc;
using Sym.Api.DTOs;
using Sym.Core.Interfaces;
using Sym.Domain.Entities;

namespace Sym.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModelParameterDataController : ControllerBase
    {
        private readonly IModelParameterDataService _modelParameterDataService;

        public ModelParameterDataController(IModelParameterDataService modelParameterDataService)
        {
            _modelParameterDataService = modelParameterDataService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDataByIdAsync(string id)
        {
            var data = await _modelParameterDataService.GetDataByIdAsync(id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> AddDataAsync([FromBody] ModelParameterDataDTO dataDto)
        {
            var data = new ModelParameterData
            {
                Id = dataDto.Id,
                Name = dataDto.Name,
                Value = dataDto.Value
            };
            await _modelParameterDataService.AddDataAsync(data);
            return CreatedAtAction(nameof(GetDataByIdAsync), new { id = data.Id }, data);
        }
    }
}
