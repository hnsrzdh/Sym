using Microsoft.AspNetCore.Mvc;
using Sym.Api.DTOs;
using Sym.Core.UseCases;
using Sym.Domain.Entities;

[ApiController]
[Route("api/[controller]")]
public class ModelController : ControllerBase
{
    private readonly ModelUseCase _modelUseCase;

    public ModelController(ModelUseCase modelUseCase)
    {
        _modelUseCase = modelUseCase;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetModelByIdAsync(string id)
    {
        var model = await _modelUseCase.GetModelByIdAsync(id);
        if (model == null) return NotFound();
        return Ok(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllModelsAsync()
    {
        var models = await _modelUseCase.GetAllModelsAsync();
        return Ok(models);
    }

    [HttpPost]
    public async Task<IActionResult> AddModelAsync([FromBody] ModelDTO modelDto)
    {
        var model = new Model
        {
            Id = modelDto.Id,
            Name = modelDto.Name,
            Description = modelDto.Description,
            Parameters = modelDto.Parameters.Select(p => new ModelParameter
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description
            }).ToList(),
            Formula = modelDto.Formula.Select(f => new ModelFormula
            {
                Id = f.Id,
                Name = f.Name,
                Formula = f.Formula
            }).ToList()
        };

        await _modelUseCase.AddModelAsync(model);
        return CreatedAtAction(nameof(GetModelByIdAsync), new { id = model.Id }, model);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateModelAsync(string id, [FromBody] ModelDTO modelDto)
    {
        var model = await _modelUseCase.GetModelByIdAsync(id);
        if (model == null) return NotFound();

        model.Name = modelDto.Name;
        model.Description = modelDto.Description;
        model.Parameters = modelDto.Parameters.Select(p => new ModelParameter
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description
        }).ToList();
        model.Formula = modelDto.Formula.Select(f => new ModelFormula
        {
            Id = f.Id,
            Name = f.Name,
            Formula = f.Formula
        }).ToList();

        await _modelUseCase.UpdateModelAsync(model);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteModelAsync(string id)
    {
        var model = await _modelUseCase.GetModelByIdAsync(id);
        if (model == null) return NotFound();

        await _modelUseCase.DeleteModelAsync(id);
        return NoContent();
    }
}