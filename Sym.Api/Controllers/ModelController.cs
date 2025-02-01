using Microsoft.AspNetCore.Mvc;
using Sym.Domain.DTOs;
using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System.Text.Json;
using System.Text;
using OfficeOpenXml;
using System.Text.Encodings.Web;
using MathNet.Numerics.Statistics;
using AutoMapper;
using Sym.Core.UseCases;

[ApiController]
[Route("api/[controller]")]
public class ModelController : ControllerBase
{
    private readonly AutoMapper.IMapper _mapper;
    private readonly IModelService _modelService;

    public ModelController(IModelService modelService, IMapper mapper)
    {
        _mapper = mapper;
        _modelService = modelService;
    }


    [HttpGet("GetModel{id}")]
    public async Task<IActionResult> GetModelAsync(int id)
    {
        var mapConfig = _mapper.ConfigurationProvider;
        mapConfig.AssertConfigurationIsValid();

        if (id == 0)
        {
            Model model = new Model();
            model.Name = "mass";
            model.Description = "";

            Formula formula = new Formula();
            formula.Name = "main";
            formula.Value = "mX=mS+dmD+dm+dmC+dB";
            formula.Result = new TypeResult
            {
                Name = "mX",
                Unit = "g",
                Distribution = new DistributionAutomatic(),
                CapabilityProof = new TypeResultCapabilityProof { Enabled = false },
                ComplianceAssessment = new TypeResultComplianceAssessment { Enabled = false }
            };
            formula.Parameters = new List<TypeInputParameter>{
                new TypeBStandardUncertainty
                {
                    Name="mS",
                    Unit="g",
                    StandardUncertainty= 0.0225,
                    Value= 10000.005
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="dmD",
                    Unit="g",
                    HalfWidthOfLimit= 0.015,
                    Value= 0
                },
                new TypeBNormalProbabilityDistribution
                {
                    Name="dm",
                    Unit="g",
                    StandardUncertainty= 0.0144,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="dmC",
                    Unit="g",
                    HalfWidthOfLimit= 0.01,
                    Value= 0
                },
                 new TypeBRectangularProbabilityDistribution
                {
                    Name="dB",
                    Unit="g",
                    HalfWidthOfLimit= 0.01,
                    Value= 0
                },
            };
            formula.MonteCarloSimulation=new MonteCarloSimulation { Enabled = false };
            model.Formules.Add(formula);
            model.Regressions = new List<Regression>();

            var result = _mapper.Map<ModelDTO>(model);

            return Ok(result);
        }
        else if (id == 1)
        {
            Model model = new Model();
            model.Name = "hydrometer";
            model.Description = "";

            Formula formula = new Formula();
            formula.Name = "11";
            formula.Value = "EH11=Htest11-Href11+DHcal_ref11+DHdrift_ref+DH+DHrepro_ref+DHres_ref+DHhys_ref+DHsalt_stab+DHsalt_hom+DHres_UUT";
            formula.Result = new TypeResult
            {
                Name = "EH11",
                Unit = "%RH",
                Distribution = new DistributionAutomatic(),
                CapabilityProof = new TypeResultCapabilityProof 
                { 
                    Enabled = true,
                    Tolerance=5,
                    Limit=1
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                { 
                    Enabled = true,
                    DecisionRole= TypeResultDecisionRoles.SimpleAcceptance_SimpleRejection,
                    EnableLowerLimit= true,
                    EnableUpperLimit= true,
                    LowerLimit=-2.5,
                    UpperLimit=2.5
                }
            };
            formula.Parameters = new List<TypeInputParameter>{
                new TypeA
                {
                    Name="Htest11",
                    Unit="%RH",
                    UncertaintyEvaluation=  TypeAUncertaintyEvaluations.Experimental,
                    Observations=new List<double>
                    {
                        0,
                        0,
                        0
                    }
                },
                new TypeA
                {
                    Name="Href11",
                    Unit="%RH",
                    UncertaintyEvaluation=  TypeAUncertaintyEvaluations.Experimental,
                    Observations=new List<double>
                    {
                        0,
                        0
                    }
                },
                new TypeBExpandedUncertainty
                {
                    Name="DHcal_ref11",
                    Unit="g/mol",
                    ExpandedUncertainty= 2,
                    Value= 0,
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHdrift_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.2,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DH",
                    Unit="",
                    HalfWidthOfLimit= 0.01,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHrepro_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHres_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHhys_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHsalt_stab",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHsalt_hom",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHres_UUT",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                },
            };
            formula.MonteCarloSimulation = new MonteCarloSimulation { Enabled = true };
            model.Formules.Add(formula);

            formula = new Formula();
            formula.Name = "33";
            formula.Value = "EH33=Htest33-Href33+DHcal_ref33+DHdrift_ref+DH+DHrepro_ref+DHres_ref+DHhys_ref+DHsalt_stab+DHsalt_hom+DHres_UUT";
            formula.Result = new TypeResult
            {
                Name = "EH33",
                Unit = "%RH",
                Distribution = new DistributionAutomatic(),
                CapabilityProof = new TypeResultCapabilityProof
                {
                    Enabled = true,
                    Tolerance = 5,
                    Limit = 1
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                {
                    Enabled = true,
                    DecisionRole = TypeResultDecisionRoles.SimpleAcceptance_SimpleRejection,
                    EnableLowerLimit = true,
                    EnableUpperLimit = true,
                    LowerLimit = -2.5,
                    UpperLimit = 2.5
                }
            };
            formula.Parameters = new List<TypeInputParameter>{
                new TypeA
                {
                    Name="Htest33",
                    Unit="%RH",
                    UncertaintyEvaluation=  TypeAUncertaintyEvaluations.Experimental,
                    Observations=new List<double>
                    {
                        0,
                        0,
                        0
                    }
                },
                new TypeA
                {
                    Name="Href33",
                    Unit="%RH",
                    UncertaintyEvaluation=  TypeAUncertaintyEvaluations.Experimental,
                    Observations=new List<double>
                    {
                        0,
                        0
                    }
                },
                new TypeBExpandedUncertainty
                {
                    Name="DHcal_ref33",
                    Unit="g/mol",
                    ExpandedUncertainty= 2,
                    Value= 0,
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHdrift_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.2,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DH",
                    Unit="",
                    HalfWidthOfLimit= 0.01,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHrepro_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHres_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHhys_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHsalt_stab",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHsalt_hom",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHres_UUT",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                },
            };
            formula.MonteCarloSimulation = new MonteCarloSimulation { Enabled = false };
            model.Formules.Add(formula);

            formula = new Formula();
            formula.Name = "57";
            formula.Value = "EH57=Htest57-Href57+DHcal_ref57+DHdrift_ref+DH+DHrepro_ref+DHres_ref+DHhys_ref+DHsalt_stab+DHsalt_hom+DHres_UUT";
            formula.Result = new TypeResult
            {
                Name = "EH57",
                Unit = "%RH",
                Distribution = new DistributionAutomatic(),
                CapabilityProof = new TypeResultCapabilityProof
                {
                    Enabled = true,
                    Tolerance = 5,
                    Limit = 1
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                {
                    Enabled = true,
                    DecisionRole = TypeResultDecisionRoles.SimpleAcceptance_SimpleRejection,
                    EnableLowerLimit = true,
                    EnableUpperLimit = true,
                    LowerLimit = -2.5,
                    UpperLimit = 2.5
                }
            };
            formula.Parameters = new List<TypeInputParameter>{
                new TypeA
                {
                    Name="Htest57",
                    Unit="%RH",
                    UncertaintyEvaluation=  TypeAUncertaintyEvaluations.Experimental,
                    Observations=new List<double>
                    {
                        0,
                        0,
                        0
                    }
                },
                new TypeA
                {
                    Name="Href57",
                    Unit="%RH",
                    UncertaintyEvaluation=  TypeAUncertaintyEvaluations.Experimental,
                    Observations=new List<double>
                    {
                        0,
                        0
                    }
                },
                new TypeBExpandedUncertainty
                {
                    Name="DHcal_ref57",
                    Unit="g/mol",
                    ExpandedUncertainty= 2,
                    Value= 0,
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHdrift_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.2,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DH",
                    Unit="",
                    HalfWidthOfLimit= 0.01,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHrepro_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHres_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHhys_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHsalt_stab",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHsalt_hom",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHres_UUT",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                },
            };
            formula.MonteCarloSimulation = new MonteCarloSimulation { Enabled = false };
            model.Formules.Add(formula);

            formula = new Formula();
            formula.Name = "75";
            formula.Value = "EH75=Htest75-Href75+DHcal_ref75+DHdrift_ref+DH+DHrepro_ref+DHres_ref+DHhys_ref+DHsalt_stab+DHsalt_hom+DHres_UUT";
            formula.Result = new TypeResult
            {
                Name = "EH75",
                Unit = "%RH",
                Distribution = new DistributionAutomatic(),
                CapabilityProof = new TypeResultCapabilityProof
                {
                    Enabled = true,
                    Tolerance = 5,
                    Limit = 1
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                {
                    Enabled = true,
                    DecisionRole = TypeResultDecisionRoles.SimpleAcceptance_SimpleRejection,
                    EnableLowerLimit = true,
                    EnableUpperLimit = true,
                    LowerLimit = -2.5,
                    UpperLimit = 2.5
                }
            };
            formula.Parameters = new List<TypeInputParameter>{
                new TypeA
                {
                    Name="Htest75",
                    Unit="%RH",
                    UncertaintyEvaluation=  TypeAUncertaintyEvaluations.Experimental,
                    Observations=new List<double>
                    {
                        0,
                        0,
                        0
                    }
                },
                new TypeA
                {
                    Name="Href75",
                    Unit="%RH",
                    UncertaintyEvaluation=  TypeAUncertaintyEvaluations.Experimental,
                    Observations=new List<double>
                    {
                        0,
                        0
                    }
                },
                new TypeBExpandedUncertainty
                {
                    Name="DHcal_ref75",
                    Unit="g/mol",
                    ExpandedUncertainty= 2,
                    Value= 0,
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHdrift_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.2,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DH",
                    Unit="",
                    HalfWidthOfLimit= 0.01,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHrepro_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHres_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHhys_ref",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHsalt_stab",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHsalt_hom",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.1,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DHres_UUT",
                    Unit="%RH",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                },
            };
            formula.MonteCarloSimulation = new MonteCarloSimulation { Enabled = false };
            model.Formules.Add(formula);

            model.Regressions = new List<Regression>
            {
                new Regression
                {
                    Quantities=new List<string>
                    {
                        "Htest11", "Htest33", "Htest57", "Htest75"
                    },
                    ExpandedUncertainies=new List<string>
                    {
                        "EH11", "EH33", "EH57", "EH75"
                    }
                },
            };

            var result = _mapper.Map<ModelDTO>(model);

            return Ok(result);
        }
        else if (id == 2)
        {
            Model model = new Model();
            model.Name = "weight";
            model.Description = "";

            Formula formula = new Formula();
            formula.Name = "1";
            formula.Value = "mx1=1.0007+Dmcal1+Dmdrift1+Drep1+Usensitivity+sqrt(2)*Dresolution+Deccentricity+1.0007*0.0036*(8000.0-8000.0)/(8000.0*8000.0)+(upt)^2*(1.0007*((0.34848*PA-0.009*Phi*exp(0.061*tA))/(273.15+tA)-1.2))^2/8000.0^4+1.0007^2*((0.34848*PA-0.009*Phi*exp(0.061*tA))/(273.15+tA)-1.2)*(((0.34848*PA-0.009*Phi*exp(0.061*tA))/(273.15+tA)-1.2)-2*(1.20-1.2))*(80)^2/8000.0^4";
            formula.Result = new TypeResult
            {
                Name = "mx1",
                Unit = "mg",
                Distribution = new DistributionNormal(),
                CapabilityProof = new TypeResultCapabilityProof 
                { 
                    Enabled = true,
                    Tolerance=0.04,
                    Limit=3
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                { 
                    Enabled = true,
                    DecisionRole= TypeResultDecisionRoles.StringentAcceptance_RelaxedRejection,
                    EnableLowerLimit= true,
                    EnableUpperLimit= true,
                    LowerLimit= 0.98,
                    UpperLimit= 1.02
                }
            };
            formula.Parameters = new List<TypeInputParameter>{
                new TypeBExpandedUncertainty
                {
                    Name="Dmcal1",
                    Unit="mg",
                    ExpandedUncertainty=0.0006,
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Dmdrift1",
                    Unit="mg",
                    HalfWidthOfLimit= 0,
                    Value= 0
                },
                new TypeA
                {
                    Name="Drep1",
                    Unit="mg",
                    UncertaintyEvaluation= TypeAUncertaintyEvaluations.PooledEstimate,
                    Observations=new List<double>{1,-1,-2.5},
                    StandardDeviation=0.0005
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Usensitivity",
                    Unit="mg",
                    HalfWidthOfLimit= 0,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Dresolution",
                    Unit="mg",
                    HalfWidthOfLimit= 0.0005,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Deccentricity",
                    Unit="mg",
                    HalfWidthOfLimit= 0.001,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="upt",
                    Unit="kg/m3",
                    HalfWidthOfLimit= 60,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="PA",
                    Unit="hPa",
                    HalfWidthOfLimit= 2,
                    Value= 890
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Phi",
                    Unit="%RH",
                    HalfWidthOfLimit= 2,
                    Value= 50
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="tA",
                    Unit="°C",
                    HalfWidthOfLimit= 0.5,
                    Value= 20
                },
            };
            formula.MonteCarloSimulation = new MonteCarloSimulation { Enabled = false };
            model.Formules.Add(formula);

            model.Regressions = new List<Regression>();

            var result = _mapper.Map<ModelDTO>(model);

            return Ok(result);
        }
        else if (id == 3)
        {
            Model model = new Model();
            model.Name = "sampler";
            model.Description = "";

            Formula formula = new Formula();
            formula.Name = "1";
            formula.Value = "V201=(m21-0-mE+DmuB+DmLB+DmRB1+DmRB2+DmrB1+DmrB2+DmTDB)*(1000*(8000-(((0.34844*Pa_IND)+(Phia_IND)*(-0.00252*(273.15)+0.020582))/(273.15+273.15)))/(8000*((999.85308+0.0632693*tW-0.008523829*tW^2+0.00006943248*tW^3-0.0000003821216*tW^4)-(((0.34844*Pa_IND)+(Phia_IND)*(-0.00252*(ta_IND)+0.020582))/(ta_IND+273.15)))))*(1-0.00001*(td-20))";
            formula.Result = new TypeResult
            {
                Name = "V201",
                Unit = "mg",
                Distribution = new DistributionNormal(),
                CapabilityProof = new TypeResultCapabilityProof 
                { 
                    Enabled = true,
                    Tolerance= 0.16,
                    Limit=1
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                { 
                    Enabled = true,
                    DecisionRole= TypeResultDecisionRoles.RelaxedAcceptance_StringentRejection,
                    EnableLowerLimit= true,
                    EnableUpperLimit= true,
                    LowerLimit= 0.88,
                    UpperLimit= 1.12
                }
            };
            formula.Parameters = new List<TypeInputParameter>{
                new TypeA
                {
                    Name="m21",
                    Unit="mg",
                    UncertaintyEvaluation= TypeAUncertaintyEvaluations.Experimental,
                    Observations=new List<double>{1.007,1.022,1.020,1.011,1.004,0.979,0.991,0.976,0.996,1.003 },
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="mE",
                    Unit="mg",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                },
                new TypeBExpandedUncertainty
                {
                    Name="DmuB",
                    Unit="mg",
                    ExpandedUncertainty=0.0045,
                    Value= 0,
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmLB",
                    Unit="mg",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmRB1",
                    Unit="mg",
                    HalfWidthOfLimit= 0.001,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmRB2",
                    Unit="mg",
                    HalfWidthOfLimit= 0.001,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmrB1",
                    Unit="mg",
                    HalfWidthOfLimit= 0.0005,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmrB2",
                    Unit="mg",
                    HalfWidthOfLimit= 0.0005,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmTDB",
                    Unit="mg",
                    HalfWidthOfLimit= 0.001,
                    Value= 0
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Pa_IND",
                    Unit="mg",
                    HalfWidthOfLimit= 1,
                    Value= 890
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="ta_IND",
                    Unit="mg",
                    HalfWidthOfLimit= 0.5,
                    Value= 20
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Phia_IND",
                    Unit="mg",
                    HalfWidthOfLimit= 5,
                    Value= 50
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="tW",
                    Unit="mg",
                    HalfWidthOfLimit= 0.05,
                    Value= 19.7
                },
                new TypeBRectangularProbabilityDistribution
                {
                    Name="td",
                    Unit="mg",
                    HalfWidthOfLimit= 1,
                    Value= 20
                },
            };
            formula.MonteCarloSimulation = new MonteCarloSimulation { Enabled = false };
            model.Formules.Add(formula);

            model.Regressions = new List<Regression>();

            var result = _mapper.Map<ModelDTO>(model);

            return Ok(result);
        }

        return Ok("invalid 'id'");
    }

    [HttpGet("GetModelAsExcelFile{name}")]
    public async Task<IActionResult> GetModelByNameAsExcelAsync(string name)
    {
        //var model = await _modelUseCase.GetModelByNameAsync(name);
        //if (model == null)
        //    return NotFound();

        string fileName = Guid.NewGuid().ToString() + ".xlsx";
        fileName = Path.Combine("uploads", fileName);

        //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        //using (ExcelPackage package = new ExcelPackage())
        //{
        //    foreach (var result in model.Results)
        //    {
        //        if (result.Name == "Budget")
        //        {
        //            var ws = package.Workbook.Worksheets.Add("Budget");
        //        }
        //        else
        //        {
        //            var ws = package.Workbook.Worksheets.Add(result.Name);
        //            ws.Cells[1, 1].Value = "Quantity";
        //            ws.Cells[1, 2].Value = "Value";
        //            ws.Cells[1, 3].Value = "Standard Uncertainty";
        //            ws.Cells[1, 4].Value = "Distribution";
        //            ws.Cells[1, 5].Value = "DoF";
        //            ws.Cells[1, 6].Value = "Sensitivity Coeff.";
        //            ws.Cells[1, 7].Value = "Uncertainty Contribution";
        //            ws.Cells[1, 8].Value = "Relative Contribution";

        //        }

        //    }


        //    FileInfo file = new FileInfo(fileName);
        //    package.SaveAs(file);

        //}
        return Ok(Path.GetFileName(fileName));
    }

    [HttpPost]
    public async Task<IActionResult> AddModelAsync(ModelDTO modelDto)
    {
        try
        {
            var model = _mapper.Map<Model>(modelDto);

            model = await _modelService.CalculateGUF(model);
            model = await _modelService.CalculateRegression(model);

            return Ok(_mapper.Map<ModelDTO>(model));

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
            //excelFileName=Path.Combine("uploads", excelFileName);
            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            //ModelDTO modelDto = new ModelDTO()
            //{
            //    Formules = new List<FormulaDTO>(),
            //    Parameters = new List<TypeResultDTO>(),
            //    Results = new List<TypeAObservationDTO>()
            //};
            //using (var package = new ExcelPackage(new FileInfo(excelFileName)))
            //{
            //    foreach (var ws in package.Workbook.Worksheets)
            //    {
            //        if (ws.Name.ToLower() == "model")
            //        {
            //            modelDto.Name = ws.Cells[1, 2].Value.ToString();
            //            modelDto.Description = "";
            //            for (int row = 3; row <= ws.Dimension.End.Row; row++)
            //            {
            //                if (ws.Cells[row, 1].Value == null || string.IsNullOrEmpty(ws.Cells[row, 1].Value.ToString()))
            //                    break;

            //                FormulaDTO formula = new FormulaDTO
            //                {
            //                    ModelName = modelDto.Name,
            //                    Name = "",
            //                    Value = ws.Cells[row, 1].Value.ToString(),
            //                };
            //                modelDto.Formules.Add(formula);
            //            }
            //        }
            //        if (ws.Name.ToLower() == "budget")
            //        {
            //            TypeResultDTO parameter = new TypeResultDTO()
            //            {
            //                ModelName = modelDto.Name,
            //                Name = "Budget",
            //                Data = new List<TypeADTO>()
            //            };
            //            for (int row = 1; row <= ws.Dimension.End.Row; row++)
            //            {
            //                if (ws.Cells[row, 1].Value == null || string.IsNullOrEmpty(ws.Cells[row, 1].Value.ToString()))
            //                    break;

            //                TypeADTO data = new TypeADTO();
            //                data.Name = ws.Cells[row, 1].Value.ToString().Trim();
            //                data.Type = "double";
            //                data.Unit = "";
            //                data.Value = ws.Cells[row, 2].Value.ToString();

            //                parameter.Data.Add(data);
            //            }
            //            modelDto.Parameters.Add(parameter);
            //        }
            //        if (ws.Name.ToLower().StartsWith("p"))
            //        {
            //            string[] names = ws.Cells[1, 2].Value.ToString().Split(',');
            //            List<TypeADTO> datas = new List<TypeADTO>();
            //            for (int row = 3; row <= ws.Dimension.End.Row; row++)
            //            {
            //                if (ws.Cells[row, 1].Value == null || string.IsNullOrEmpty(ws.Cells[row, 1].Value.ToString()))
            //                    break;

            //                string name = ws.Cells[row, 1].Value.ToString();
            //                string type = ws.Cells[row, 2].Value.ToString().ToLower();
            //                string unit = ws.Cells[row, 3].Value == null ? "" : ws.Cells[row, 3].Value.ToString();
            //                string strValue = ws.Cells[row, 4].Value.ToString();

            //                TypeADTO data = new TypeADTO();
            //                data.Name = name.Trim();
            //                data.Type = type.Trim();
            //                data.Unit = unit.Trim();
            //                data.Value = strValue.Trim();

            //                datas.Add(data);
            //            }

            //            for (int i = 0; i < names.Length; i++)
            //            {
            //                TypeResultDTO parameter = new TypeResultDTO()
            //                {
            //                    ModelName = modelDto.Name,
            //                    Name = names[i].Trim(),
            //                    Data = new List<TypeADTO>()
            //                };
            //                parameter.Data.AddRange(datas);
            //                modelDto.Parameters.Add(parameter);

            //            }
            //        }
            //    }
            //}

            //var model = _modelMapper.MapToDomain(modelDto);
            //var isValid = await _modelService.Validate(model);
            //if (!isValid)
            //{
            //    throw new Exception("Model is not valid");
            //}
            //model = await _modelService.CalculateGUF(model);
            //model = await _modelService.CalculateBudget(model);

            //await _modelUseCase.AddModelAsync(model);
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
        //var model = await _modelUseCase.GetModelByNameAsync(name);
        //if (model == null) return NotFound();

        //await _modelUseCase.DeleteModelAsync(name);
        return Ok("model is deleted from database sucessfully!");
    }

}