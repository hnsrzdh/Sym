using Microsoft.AspNetCore.Mvc;
using Sym.Domain.DTOs;
using Sym.Core.Interfaces;
using Sym.Domain.Entities;
//using Newtonsoft.Json;
using System.Text.Json;
using System.Text;
using OfficeOpenXml;
using System.Text.Encodings.Web;
using MathNet.Numerics.Statistics;

[ApiController]
[Route("api/[controller]")]
public class ModelController : ControllerBase
{
    private readonly IModelUseCase _modelUseCase;
    private readonly IModelMapper _modelMapper;
    private readonly IModelService _modelService;

    public ModelController(IModelUseCase modelUseCase, IModelMapper modelMapper, IModelService modelService)
    {
        _modelUseCase = modelUseCase;
        _modelMapper = modelMapper;
        _modelService = modelService;
    }

    [HttpGet("GetModelAsJson{name}")]
    public async Task<IActionResult> GetModelByNameAsync(string name)
    {
        var model = await _modelUseCase.GetModelByNameAsync(name);
        if (model == null)
            return NotFound();
        return Ok(_modelMapper.MapToDTO(model));
    }
    [HttpGet("GetModelAsExcelFile{name}")]
    public async Task<IActionResult> GetModelByNameAsExcelAsync(string name)
    {
        var model = await _modelUseCase.GetModelByNameAsync(name);
        if (model == null)
            return NotFound();

        string fileName = Guid.NewGuid().ToString() + ".xlsx";
        fileName = Path.Combine("uploads", fileName);

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using (ExcelPackage package = new ExcelPackage())
        {
            foreach (var result in model.Results)
            {
                if (result.Name == "Budget")
                {
                    var ws = package.Workbook.Worksheets.Add("Budget");
                }
                else
                {
                    var ws = package.Workbook.Worksheets.Add(result.Name);
                    ws.Cells[1, 1].Value = "Quantity";
                    ws.Cells[1, 2].Value = "Value";
                    ws.Cells[1, 3].Value = "Standard Uncertainty";
                    ws.Cells[1, 4].Value = "Distribution";
                    ws.Cells[1, 5].Value = "DoF";
                    ws.Cells[1, 6].Value = "Sensitivity Coeff.";
                    ws.Cells[1, 7].Value = "Uncertainty Contribution";
                    ws.Cells[1, 8].Value = "Relative Contribution";

                }

            }


            FileInfo file = new FileInfo(fileName);
            package.SaveAs(file);

        }
        return Ok(Path.GetFileName(fileName));
    }

    [HttpPost]
    public async Task<IActionResult> AddModelAsync(ModelDTO modelDto)
    {
        try
        {
            var model = _modelMapper.MapToDomain(modelDto);
            var isValid= await _modelService.Validate(model);
            if (!isValid)
            {
                throw new Exception("Model is not valid");
            }
            model = await _modelService.CalculateGUF(model);
            model = await _modelService.CalculateBudget(model);

            await _modelUseCase.AddModelAsync(model);
            return Ok("model is inserted to database sucessfully!");

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{excelFileName}")]
    public async Task<IActionResult> AddModelFromExcelAsync(string excelFileName)
    { 
        try
        {
            excelFileName=Path.Combine("uploads", excelFileName);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            ModelDTO modelDto = new ModelDTO()
            {
                Formules = new List<FormulaDTO>(),
                Parameters = new List<ParameterDTO>(),
                Results = new List<ResultDTO>()
            };
            using (var package = new ExcelPackage(new FileInfo(excelFileName)))
            {
                foreach (var ws in package.Workbook.Worksheets)
                {
                    if (ws.Name.ToLower() == "model")
                    {
                        modelDto.Name = ws.Cells[1, 2].Value.ToString();
                        modelDto.Description = "";
                        for (int row = 3; row <= ws.Dimension.End.Row; row++)
                        {
                            if (ws.Cells[row, 1].Value == null || string.IsNullOrEmpty(ws.Cells[row, 1].Value.ToString()))
                                break;

                            FormulaDTO formula = new FormulaDTO
                            {
                                ModelName = modelDto.Name,
                                Name = "",
                                Value = ws.Cells[row, 1].Value.ToString(),
                            };
                            modelDto.Formules.Add(formula);
                        }
                    }
                    if (ws.Name.ToLower() == "budget")
                    {
                        ParameterDTO parameter = new ParameterDTO()
                        {
                            ModelName = modelDto.Name,
                            Name = "Budget",
                            Data = new List<ParameterDataDTO>()
                        };
                        for (int row = 1; row <= ws.Dimension.End.Row; row++)
                        {
                            if (ws.Cells[row, 1].Value == null || string.IsNullOrEmpty(ws.Cells[row, 1].Value.ToString()))
                                break;

                            ParameterDataDTO data = new ParameterDataDTO();
                            data.Name = ws.Cells[row, 1].Value.ToString().Trim();
                            data.Type = "double";
                            data.Unit = "";
                            data.Value = ws.Cells[row, 2].Value.ToString();

                            parameter.Data.Add(data);
                        }
                        modelDto.Parameters.Add(parameter);
                    }
                    if (ws.Name.ToLower().StartsWith("p"))
                    {
                        string[] names = ws.Cells[1, 2].Value.ToString().Split(',');
                        List<ParameterDataDTO> datas = new List<ParameterDataDTO>();
                        for (int row = 3; row <= ws.Dimension.End.Row; row++)
                        {
                            if (ws.Cells[row, 1].Value == null || string.IsNullOrEmpty(ws.Cells[row, 1].Value.ToString()))
                                break;

                            string name = ws.Cells[row, 1].Value.ToString();
                            string type = ws.Cells[row, 2].Value.ToString().ToLower();
                            string unit = ws.Cells[row, 3].Value == null ? "" : ws.Cells[row, 3].Value.ToString();
                            string strValue = ws.Cells[row, 4].Value.ToString();

                            ParameterDataDTO data = new ParameterDataDTO();
                            data.Name = name.Trim();
                            data.Type = type.Trim();
                            data.Unit = unit.Trim();
                            data.Value = strValue.Trim();

                            datas.Add(data);
                        }

                        for (int i = 0; i < names.Length; i++)
                        {
                            ParameterDTO parameter = new ParameterDTO()
                            {
                                ModelName = modelDto.Name,
                                Name = names[i].Trim(),
                                Data = new List<ParameterDataDTO>()
                            };
                            parameter.Data.AddRange(datas);
                            modelDto.Parameters.Add(parameter);

                        }
                    }
                }
            }

            var model = _modelMapper.MapToDomain(modelDto);
            var isValid = await _modelService.Validate(model);
            if (!isValid)
            {
                throw new Exception("Model is not valid");
            }
            model = await _modelService.CalculateGUF(model);
            model = await _modelService.CalculateBudget(model);

            await _modelUseCase.AddModelAsync(model);
            return Ok("model is inserted to database sucessfully!");

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{name}")]
    public async Task<IActionResult> DeleteModelAsync(string name)
    {
        var model = await _modelUseCase.GetModelByNameAsync(name);
        if (model == null) return NotFound();

        await _modelUseCase.DeleteModelAsync(name);
        return Ok("model is deleted from database sucessfully!");
    }

}