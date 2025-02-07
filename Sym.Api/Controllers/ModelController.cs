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
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;

[ApiController]
[Route("api/[controller]")]
public class ModelController : ControllerBase
{
    private readonly AutoMapper.IMapper _mapper;
    private readonly IModelUseCase _modelService;

    public ModelController(IModelUseCase modelService, IMapper mapper)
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
            formula.MonteCarloSimulation = new MonteCarloSimulation { Enabled = false };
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
            formula.Value = "mx1=1.0007+Dms1+Drep1+Dmbalance+Dbuoyancy";
            formula.SubValues = new List<string>
            {
                "Dbuoyancy=1.0007*0.0036*(8000-8000)/(8000*8000)+(upt)^2*(1.0007*(pa-1.2))^2/8000^4+1.0007^2*(pa-1.2)*((pa-1.2)-2*(1.20-1.2))*(80)^2/8000^4",
                "Dms1=Dmcal1+Dmdrift1",
                "Dmbalance=Usensitivity+sqrt(2)*Dresolution+Deccentricity",
                "pa=(0.34848*PA-0.009*Phi*exp(0.061*tA))/(273.15+tA)",
            };
            formula.Result = new TypeResult
            {
                Name = "mx1",
                Unit = "mg",
                Distribution = new DistributionNormal(),
                CapabilityProof = new TypeResultCapabilityProof
                {
                    Enabled = true,
                    Tolerance = 0.04,
                    Limit = 3
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                {
                    Enabled = true,
                    DecisionRole = TypeResultDecisionRoles.StringentAcceptance_RelaxedRejection,
                    EnableLowerLimit = true,
                    EnableUpperLimit = true,
                    LowerLimit = 0.98,
                    UpperLimit = 1.02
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
                    Tolerance = 0.16,
                    Limit = 1
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                {
                    Enabled = true,
                    DecisionRole = TypeResultDecisionRoles.RelaxedAcceptance_StringentRejection,
                    EnableLowerLimit = true,
                    EnableUpperLimit = true,
                    LowerLimit = 0.88,
                    UpperLimit = 1.12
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
        else if (id == 4)
        {
            Model model = new Model();
            model.Name = "Sampler 1";
            model.Description = "";

            Formula formula = new Formula();
            formula.Name = "V201";
            formula.Result = new TypeResult
            {
                Name = "V201",
                Unit = "μl",
                Distribution = new DistributionNormal
                {
                    CoverageFactor = 2,
                },
                CapabilityProof = new TypeResultCapabilityProof
                {
                    Enabled = true,
                    Tolerance = 0.16,
                    Limit = 3,
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                {
                    Enabled = true,
                    DecisionRole = TypeResultDecisionRoles.StringentAcceptance_StringentRejection,
                    EnableLowerLimit = true,
                    LowerLimit = 0.88,
                    EnableUpperLimit = true,
                    UpperLimit = 1.12,
                }
            };
            formula.Value = "V201=(m21-0-mE+DmuB+DmLB+DmRB1+DmRB2+DmrB1+DmrB2+DmTDB)*(1000*(8000-(((0.34844*Pa_IND)+(Qa_IND)*(-0.00252*(ta_IND)+0.020582))" +
                "/(ta_IND+273.15)))/(8000*((999.85308+0.0632693*tW-0.008523829*tW^2+0.00006943248*tW^3-0.0000003821216*tW^4)" +
                "-(((0.34844*Pa_IND)+(Qa_IND)*(-0.00252*(ta_IND)+0.020582))/(ta_IND+273.15)))))*(1-0.00001*(td-20))";
            formula.Parameters = new List<TypeInputParameter>
            {
                new TypeA
                {
                    Name= "m21",
                    Unit="mg",
                    UncertaintyEvaluation=  TypeAUncertaintyEvaluations.Experimental,
                    Observations= new List<double>{
                        1.007,
                        1.022,
                        1.020,
                        1.011,
                        1.004,
                        0.979,
                        0.991,
                        0.976,
                        0.996,
                        1.003
                    }
                }, //m21
                new TypeBRectangularProbabilityDistribution
                {
                    Name= "mE",
                    Unit= "mg",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                }, //mE
                new TypeBExpandedUncertainty
                {
                    Name="DmuB",
                    Unit="mg",
                    Value=0,
                    ExpandedUncertainty=0.0045,
                }, //DmuB
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmLB",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.005,
                    RelativeErrorOfUncertainty=0,
                }, //DmLB
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmRB1",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.001,
                    RelativeErrorOfUncertainty=0,
                }, //DmRB1
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmRB2",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.001,
                    RelativeErrorOfUncertainty=0,
                }, //DmRB2
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmrB1",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.0005,
                    RelativeErrorOfUncertainty=0,
                }, //DmrB1
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmrB2",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.0005,
                    RelativeErrorOfUncertainty=0,
                }, //DmrB2
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmTDB",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.001,
                    RelativeErrorOfUncertainty=0,
                }, //DmTDB
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Pa_IND",
                    Unit="hPa",
                    Value= 890,
                    HalfWidthOfLimit=1,
                    RelativeErrorOfUncertainty=0,
                }, //Pa_IND
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Qa_IND",
                    Unit="hPa",
                    Value= 50,
                    HalfWidthOfLimit=5,
                    RelativeErrorOfUncertainty=0,
                }, //Qa_IND
                new TypeBRectangularProbabilityDistribution
                {
                    Name="ta_IND",
                    Unit="°C",
                    Value= 20,
                    HalfWidthOfLimit=0.5,
                    RelativeErrorOfUncertainty=0,
                }, //ta_IND
                new TypeBRectangularProbabilityDistribution
                {
                    Name="tW",
                    Unit="°C",
                    Value= 19.7,
                    HalfWidthOfLimit=0.05,
                    RelativeErrorOfUncertainty=0,
                }, //tW
                new TypeBRectangularProbabilityDistribution
                {
                    Name="td",
                    Unit="°C",
                    Value= 20,
                    HalfWidthOfLimit=1,
                    RelativeErrorOfUncertainty=0,
                }, //td
            };
            formula.MonteCarloSimulation = new MonteCarloSimulation
            {
                NumSamples = 220000,
                Enabled = false,
            };
            model.Formules.Add(formula);
            formula = new Formula();
            formula.Name = "V205";
            formula.Result = new TypeResult
            {
                Name = "V205",
                Unit = "μl",
                Distribution = new DistributionNormal
                {
                    CoverageFactor = 2,
                },
                CapabilityProof = new TypeResultCapabilityProof
                {
                    Enabled = true,
                    Tolerance = 0.08,
                    Limit = 3,
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                {
                    Enabled = true,
                    DecisionRole = TypeResultDecisionRoles.RelaxedAcceptance_StringentRejection,
                    EnableLowerLimit = true,
                    LowerLimit = 4.88,
                    EnableUpperLimit = true,
                    UpperLimit = 5.12,
                }
            };
            formula.Value = "V205=(m25-0-mE+DmuB+DmLB+DmRB1+DmRB2+DmrB1+DmrB2+DmTDB)*(1000*(8000-(((0.34844*Pa_IND)+(Qa_IND)*(-0.00252*(ta_IND)+0.020582))" +
                "/(ta_IND+273.15)))/(8000*((999.85308+0.0632693*tW-0.008523829*tW^2+0.00006943248*tW^3-0.0000003821216*tW^4)" +
                "-(((0.34844*Pa_IND)+(Qa_IND)*(-0.00252*(ta_IND)+0.020582))/(ta_IND+273.15)))))*(1-0.00001*(td-20))";
            formula.Parameters = new List<TypeInputParameter>
            {
                new TypeA
                {
                    Name= "m25",
                    Unit="mg",
                    UncertaintyEvaluation= TypeAUncertaintyEvaluations.Experimental,
                    Observations= new List<double>{
                        4.998,
                        4.990,
                        5.005,
                        5.011,
                        4.982,
                        4.995,
                        5.000,
                        5.010,
                        5.022,
                        5.025
                    }
                }, //m21
                new TypeBRectangularProbabilityDistribution
                {
                    Name= "mE",
                    Unit= "mg",
                    HalfWidthOfLimit= 0.005,
                    Value= 0
                }, //mE
                new TypeBExpandedUncertainty
                {
                    Name="DmuB",
                    Unit="mg",
                    Value=0,
                    ExpandedUncertainty=0.0045,
                }, //DmuB
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmLB",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.005,
                    RelativeErrorOfUncertainty=0,
                }, //DmLB
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmRB1",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.001,
                    RelativeErrorOfUncertainty=0,
                }, //DmRB1
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmRB2",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.001,
                    RelativeErrorOfUncertainty=0,
                }, //DmRB2
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmrB1",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.0005,
                    RelativeErrorOfUncertainty=0,
                }, //DmrB1
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmrB2",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.0005,
                    RelativeErrorOfUncertainty=0,
                }, //DmrB2
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmTDB",
                    Unit="mg",
                    Value= 0,
                    HalfWidthOfLimit=0.001,
                    RelativeErrorOfUncertainty=0,
                }, //DmTDB
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Pa_IND",
                    Unit="hPa",
                    Value= 890,
                    HalfWidthOfLimit=1,
                    RelativeErrorOfUncertainty=0,
                }, //Pa_IND
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Qa_IND",
                    Unit="hPa",
                    Value= 50,
                    HalfWidthOfLimit=5,
                    RelativeErrorOfUncertainty=0,
                }, //Qa_IND
                new TypeBRectangularProbabilityDistribution
                {
                    Name="ta_IND",
                    Unit="°C",
                    Value= 20,
                    HalfWidthOfLimit=0.5,
                    RelativeErrorOfUncertainty=0,
                }, //ta_IND
                new TypeBRectangularProbabilityDistribution
                {
                    Name="tW",
                    Unit="°C",
                    Value= 19.7,
                    HalfWidthOfLimit=0.05,
                    RelativeErrorOfUncertainty=0,
                }, //tW
                new TypeBRectangularProbabilityDistribution
                {
                    Name="td",
                    Unit="°C",
                    Value= 20,
                    HalfWidthOfLimit=1,
                    RelativeErrorOfUncertainty=0,
                }, //td
            };
            formula.MonteCarloSimulation = new MonteCarloSimulation
            {
                NumSamples = 220000,
                Enabled = false,
            };
            model.Formules.Add(formula);
            model.Regressions = new List<Regression>
            {
                new Regression
                {
                    Quantities=new List<string>
                    {
                        "V201",
                        "V205"
                    },
                    ExpandedUncertainies=new List<string>
                    {
                        "V201",
                        "V205"
                    }
                },
            };

            var result = _mapper.Map<ModelDTO>(model);

            return Ok(result);
        }
        else if (id == 5)
        {
            Model model = new Model();
            model.Name = "Laboratory glassware — Graduated Pipette 10 ml (Scale 0.1)";
            model.Description = "";

            Formula formula = new Formula();
            formula.Name = "V10";
            formula.Value = "V10=(((I10l-0)+(DmB_CALE+DmB_CALF+DmB_RES_E+DmB_RES_F))/((0.001*(999.85308+0.0632693*(tW+DtW+tW_res)" +
                "-0.008523829*(tW+DtW+tW_res)^2+0.00006943248*(tW+DtW+tW_res)^3-0.0000003821216*(tW+DtW+tW_res)^4))-(0.001*(((0.34844*(Pa_IND+DPa+Pa_res))+" +
                "(Qa_IND+DQa+Qa_res)*(-0.00252*(ta_IND+Dta+ta_res)+0.020582))/(ta_IND+Dta+ta_res+273.15)))))*" +
                "((pB-(0.001*(((0.34844*(Pa_IND+DPa+Pa_res))+(Qa_IND+DQa+Qa_res)*(-0.00252*(ta_IND+Dta+ta_res)+0.020582))/" +
                "(ta_IND+Dta+ta_res+273.15))))/pB)*(1-0.00001*((tW+DtS)-20))+((a/2)*1)+DVevap";
            formula.Result = new TypeResult
            {
                Name = "V10",
                Unit = "ml",
                Distribution = new DistributionNormal
                {
                    CoverageFactor = 2
                },
                CapabilityProof = new TypeResultCapabilityProof
                {
                    Enabled = true,
                    Tolerance = 0.1,
                    Limit = 3
                },
                ComplianceAssessment = new TypeResultComplianceAssessment
                {
                    Enabled = true,
                    EnableLowerLimit = true,
                    EnableUpperLimit = true,
                    LowerLimit = 9.95,
                    UpperLimit = 10.05,
                    DecisionRole = TypeResultDecisionRoles.SimpleAcceptance_SimpleRejection
                },
            };
            formula.Parameters = new List<TypeInputParameter>
            {
                new TypeA
                {
                    Name="I10l",
                    Unit="g",
                    UncertaintyEvaluation= TypeAUncertaintyEvaluations.Experimental,
                    Observations=new List<double>
                    {
                        10.065,
                        10.00025,
                        10.056,
                        10.039,
                        10.025
                    }
                },  //I10l
                new TypeBExpandedUncertainty
                {
                    Name="DmB_CALE",
                    Unit="g",
                    ExpandedUncertainty=0.00015,
                    Distribution= new DistributionNormal
                    {
                        CoverageFactor=2
                    },
                    Value=0
                }, //DmB_CALE
                new TypeBExpandedUncertainty
                {
                    Name="DmB_CALF",
                    Unit="g",
                    ExpandedUncertainty=0.00018,
                    Distribution= new DistributionNormal
                    {
                        CoverageFactor=2
                    },
                    Value=0
                }, //DmB_CALF
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmB_RES_E",
                    Unit="g",
                    Value=0,
                    HalfWidthOfLimit=0.00005,
                    RelativeErrorOfUncertainty=0
                }, //DmB_RES_E
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DmB_RES_F",
                    Unit="g",
                    Value=0,
                    HalfWidthOfLimit=0.00005,
                    RelativeErrorOfUncertainty=0
                }, //DmB_RES_F
                new TypeBRectangularProbabilityDistribution
                {
                    Name="tW",
                    Unit="°C",
                    Value=20.5,
                    HalfWidthOfLimit=0.04,
                    RelativeErrorOfUncertainty=0
                }, //tW
                new TypeBExpandedUncertainty
                {
                    Name="DtW",
                    Unit="°C",
                    ExpandedUncertainty=0.01,
                    Distribution= new DistributionNormal
                    {
                        CoverageFactor=2
                    },
                    Value=0
                }, //DtW
                new TypeBRectangularProbabilityDistribution
                {
                    Name="tW_res",
                    Unit="°C",
                    Value=0,
                    HalfWidthOfLimit=0.005,
                    RelativeErrorOfUncertainty=0
                }, //tW_res
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Pa_IND",
                    Unit="hPa",
                    Value=1015,
                    HalfWidthOfLimit=0.1,
                    RelativeErrorOfUncertainty=0
                }, //Pa_IND
                new TypeBExpandedUncertainty
                {
                    Name="DPa",
                    Unit="hPa",
                    ExpandedUncertainty=0.1,
                    Distribution= new DistributionNormal
                    {
                        CoverageFactor=2
                    },
                    Value=0
                }, //DPa
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Pa_res",
                    Unit="hPa",
                    Value=0,
                    HalfWidthOfLimit=0.1,
                    RelativeErrorOfUncertainty=0
                }, //Pa_res
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Qa_IND",
                    Unit="%RH",
                    Value=50,
                    HalfWidthOfLimit=1,
                    RelativeErrorOfUncertainty=0
                }, //Qa_IND
                new TypeBExpandedUncertainty
                {
                    Name="DQa",
                    Unit="%RH",
                    ExpandedUncertainty=1,
                    Value=0
                }, //DQa
                new TypeBRectangularProbabilityDistribution
                {
                    Name="Qa_res",
                    Unit="%RH",
                    Value=0,
                    HalfWidthOfLimit=0.1,
                    RelativeErrorOfUncertainty=0
                }, //Qa_res
                new TypeBRectangularProbabilityDistribution
                {
                    Name="ta_IND",
                    Unit="°C",
                    Value=20,
                    HalfWidthOfLimit=0.105,
                    RelativeErrorOfUncertainty=0
                }, //ta_IND
                new TypeBExpandedUncertainty
                {
                    Name="Dta",
                    Unit="°C",
                    ExpandedUncertainty=0.1,
                    Value=0
                }, //Dta
                new TypeBRectangularProbabilityDistribution
                {
                    Name="ta_res",
                    Unit="°C",
                    Value=0,
                    HalfWidthOfLimit=0.005,
                    RelativeErrorOfUncertainty=0
                }, //ta_res
                new TypeBExpandedUncertainty
                {
                    Name="pB",
                    Unit="g/ml",
                    ExpandedUncertainty=0.06,
                    Value=7.96
                }, //pB
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DtS",
                    Unit="°C",
                    Value=0,
                    HalfWidthOfLimit=0.5,
                    RelativeErrorOfUncertainty=0
                }, //DtS
                new TypeBTriangularProbabilityDistribution
                {
                    Name="a",
                    Unit="ml",
                    Value=0,
                    HalfWidthOfLimit=0.025,
                    RelativeErrorOfUncertainty=0
                }, //a
                new TypeBRectangularProbabilityDistribution
                {
                    Name="DVevap",
                    Unit="ml",
                    Value=0,
                    HalfWidthOfLimit=0,
                    RelativeErrorOfUncertainty=0
                }, //DVevap
            };
            formula.MonteCarloSimulation = new MonteCarloSimulation
            {
                NumSamples = 220000,
                Enabled = true,
            };

            model.Formules.Add(formula);

            model.Regressions = new List<Regression>();

            var result = _mapper.Map<ModelDTO>(model);
            return Ok(result);
        }
        return Ok("invalid 'id'");
    }

    [HttpPost("GetModelAsExcelFile")]
    public async Task<IActionResult> GetModelByNameAsExcelAsync(ModelDTO modelDto)
    {
        var model = _mapper.Map<Model>(modelDto);

        model = await _modelService.CalculateGUF(model);
        model = await _modelService.CalculateRegression(model);

        string fileName = Guid.NewGuid().ToString() + ".xlsx";
        fileName = Path.Combine("uploads", fileName);

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using (ExcelPackage package = new ExcelPackage())
        {
            foreach (var formula in model.Formules)
            {
                var ws = package.Workbook.Worksheets.Add(formula.Name);
                ws.Cells[1, 1].Value = "Quantity";
                ws.Cells[1, 2].Value = "Value";
                ws.Cells[1, 3].Value = "Standard Uncertainty";
                ws.Cells[1, 4].Value = "Distribution";
                ws.Cells[1, 5].Value = "DoF";
                ws.Cells[1, 6].Value = "Sensitivity Coeff.";
                ws.Cells[1, 7].Value = "Uncertainty Contribution";
                ws.Cells[1, 8].Value = "Relative Contribution";

                int cc = 2;
                foreach (var par in formula.Parameters)
                {
                    ws.Cells[cc, 1].Value = par.Name;
                    ws.Cells[cc, 2].Value = par.Value;
                    ws.Cells[cc, 3].Value = par.StandardUncertainty;
                    ws.Cells[cc, 4].Value = par.Distribution.ToString().Replace("Sym.Domain.Entities.Distribution", "");
                    ws.Cells[cc, 5].Value = par.DoF;
                    ws.Cells[cc, 6].Value = par.SensitivityCoeff;
                    ws.Cells[cc, 7].Value = par.UncertaintyContribution;
                    ws.Cells[cc, 8].Value = par.RelativeContribution;
                    cc++;
                }

                cc = 2 + formula.Parameters.Count;
                ws.Cells[cc, 1].Value = "Name";
                ws.Cells[cc, 2].Value = "Value";
                ws.Cells[cc, 3].Value = "Comb. Standard Uncertainty";
                ws.Cells[cc, 4].Value = "Effective DoF";
                ws.Cells[cc + 1, 1].Value = formula.Result.Name;
                ws.Cells[cc + 1, 2].Value = formula.Result.Value;
                ws.Cells[cc + 1, 3].Value = formula.Result.StandardUncertainty;
                ws.Cells[cc + 1, 4].Value = formula.Result.DoF;

                cc += 2;
                ws.Cells[cc, 1].Value = "Name";
                ws.Cells[cc, 2].Value = "Value";
                ws.Cells[cc, 3].Value = "Expanded Uncertainty";
                ws.Cells[cc, 4].Value = "Coverage Factor";
                ws.Cells[cc, 5].Value = "Distribution";
                ws.Cells[cc + 1, 1].Value = "Result";
                ws.Cells[cc + 1, 2].Value = formula.Result.Value;
                ws.Cells[cc + 1, 3].Value = formula.Result.ExpandedUncertainty;
                ws.Cells[cc + 1, 4].Value = formula.Result.Distribution.CoverageFactor;
                ws.Cells[cc + 1, 5].Value = formula.Result.ToString().Replace("Sym.Domain.Entities.Distribution", "");

                if (formula.Result.CapabilityProof.Enabled)
                {
                    cc += 2;
                    ws.Cells[cc, 1].Value = "Capability";
                    ws.Cells[cc, 2].Value = "Index TUR";
                    ws.Cells[cc, 3].Value = "Limit Value";
                    ws.Cells[cc + 1, 1].Value = formula.Result.CapabilityProof.Acceptance;
                    ws.Cells[cc + 1, 2].Value = formula.Result.CapabilityProof.Index;
                    ws.Cells[cc + 1, 3].Value = formula.Result.CapabilityProof.Limit;
                }
                if (formula.Result.ComplianceAssessment.Enabled)
                {
                    cc += 2;
                    ws.Cells[cc, 1].Value = "Compliance";
                    ws.Cells[cc, 2].Value = "P-Inside";
                    ws.Cells[cc, 3].Value = "P-Outside";
                    ws.Cells[cc + 1, 1].Value = formula.Result.ComplianceAssessment.Acceptance;
                    ws.Cells[cc + 1, 2].Value = formula.Result.ComplianceAssessment.InsideProbability;
                    ws.Cells[cc + 1, 3].Value = formula.Result.ComplianceAssessment.OutsideProbability;

                    //draw
                    var cp = formula.Result.ComplianceAssessment;
                    double min = Math.Min(cp.RejectionLowerLimit, cp.ValueLowerLimit);
                    double max = Math.Max(cp.RejectionUpperLimit, cp.ValueUpperLimit);
                    min = min - 0.1 * (max - min);
                    max = max + 0.1 * (max - min);
                    if (min < max)
                    {
                        int width = 500, height = 100;
                        using Bitmap bitmap = new Bitmap(width, height);
                        using Graphics graphics = Graphics.FromImage(bitmap);
                        graphics.Clear(Color.White);

                        graphics.FillRectangle(Brushes.Green, 0, 30, 500, 40);
                        float al = (float)((cp.AcceptanceLowerLimit - min) / (max - min) * 500);
                        graphics.FillRectangle(Brushes.Gray, 0, 30, al, 40);
                        float au = (float)((cp.AcceptanceUpperLimit - min) / (max - min) * 500);
                        graphics.FillRectangle(Brushes.Gray, au, 30, (500 - au), 40);
                        float rl = (float)((cp.RejectionLowerLimit - min) / (max - min) * 500);
                        graphics.FillRectangle(Brushes.Red, 0, 30, rl, 40);
                        float ru = (float)((cp.RejectionUpperLimit - min) / (max - min) * 500);
                        graphics.FillRectangle(Brushes.Red, ru, 30, (500 - ru), 40);

                        float vl = (float)((cp.ValueLowerLimit - min) / (max - min) * 500);
                        float vu = (float)((cp.ValueUpperLimit - min) / (max - min) * 500);
                        float vv = (float)((cp.Value - min) / (max - min) * 500);
                        graphics.DrawLine(Pens.White, vl, 50, vu, 50);
                        graphics.DrawLine(Pens.White, vl, 40, vl, 60);
                        graphics.DrawLine(Pens.White, vu, 40, vu, 60);
                        graphics.DrawLine(Pens.White, vv, 40, vv, 60);

                        var font = new System.Drawing.Font("Arial", 9);
                        graphics.DrawString(Math.Round(cp.AcceptanceLowerLimit, 3).ToString(), font, Brushes.Black, al - 20, 70);
                        graphics.DrawString(Math.Round(cp.AcceptanceUpperLimit, 3).ToString(), font, Brushes.Black, au - 20, 70);
                        graphics.DrawString(Math.Round(cp.RejectionLowerLimit, 3).ToString(), font, Brushes.Black, rl - 20, 70);
                        graphics.DrawString(Math.Round(cp.RejectionUpperLimit, 3).ToString(), font, Brushes.Black, ru - 20, 70);
                        float ll = (float)((cp.LowerLimit - min) / (max - min) * 500);
                        float ul = (float)((cp.UpperLimit - min) / (max - min) * 500);
                        graphics.DrawString(Math.Round(cp.LowerLimit, 3).ToString(), font, Brushes.Black, ll - 20, 15);
                        graphics.DrawString(Math.Round(cp.UpperLimit, 3).ToString(), font, Brushes.Black, ul - 20, 15);


                        using var stream = new MemoryStream();
                        bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                        stream.Position = 0;
                        var picture = ws.Drawings.AddPicture("img", stream);
                        picture.SetPosition(cc + 1, 0, 4, 0);
                        picture.SetSize(500, 100);
                    }
                }
                if (formula.MonteCarloSimulation.Enabled)
                {
                    var ws2 = package.Workbook.Worksheets.Add(formula.Name + " MCS");
                    var mc = formula.MonteCarloSimulation;
                    ws2.Cells[1, 1].Value = "Value";
                    ws2.Cells[1, 2].Value = mc.Value;
                    ws2.Cells[2, 1].Value = "StandardDeviation";
                    ws2.Cells[2, 2].Value = mc.StandardDeviation;
                    ws2.Cells[3, 1].Value = "Standard Uncertainy";
                    ws2.Cells[3, 2].Value = mc.StandardUncertainy;
                    ws2.Cells[4, 1].Value = "Expanded Uncertainy";
                    ws2.Cells[4, 2].Value = mc.ExpandedUncertainy;
                    ws2.Cells[5, 1].Value = "Coverage Min";
                    ws2.Cells[5, 2].Value = mc.CoverageMin;
                    ws2.Cells[6 ,1].Value = "Coverage Max";
                    ws2.Cells[6, 2].Value = mc.CoverageMax;
                    ws2.Cells[7, 1].Value = "Coverage Factor";
                    ws2.Cells[7, 2].Value = mc.CoverageFactor;
                    ws2.Cells[8, 1].Value = "Capability Limit";
                    ws2.Cells[8, 2].Value = mc.CapabilityLimit;
                    ws2.Cells[9, 1].Value = "Capability Index";
                    ws2.Cells[9, 2].Value = mc.CapabilityIndex;
                    ws2.Cells[10, 1].Value = "Capability Accept";
                    ws2.Cells[10, 2].Value = mc.CapabilityAccept;
                    ws2.Cells[11, 1].Value = "Compliance PInside";
                    ws2.Cells[11, 2].Value = mc.CompliancePInside;
                    ws2.Cells[12, 1].Value = "Compliance POutside";
                    ws2.Cells[12, 2].Value = mc.CompliancePOutside;
                    ws2.Cells[13, 1].Value = "Compliance Accept";
                    ws2.Cells[13, 2].Value = mc.ComplianceAccept;
                    ws2.Cells[14, 1].Value = "Minimum";
                    ws2.Cells[14, 2].Value = mc.Minimum;
                    ws2.Cells[15, 1].Value = "Maximum";
                    ws2.Cells[15, 2].Value = mc.Maximum;
                    ws2.Cells[16, 1].Value = "Mean";
                    ws2.Cells[16, 2].Value = mc.Mean;

                    ws2.Cells[1, 3].Value = "Values";
                    ws2.Cells[1, 4].Value = "Frequencies";
                    for (int i = 0; i < mc.Values.Count; i++)
                    {
                        ws2.Cells[i + 2, 3].Value = mc.Values[i];
                        ws2.Cells[i + 2, 4].Value = mc.Frequencies[i];
                    }
                }
            }
            int counter = 1;
            foreach (var reg in model.Regressions)
            {
                var ws3 = package.Workbook.Worksheets.Add($"Total {counter}");
                ws3.Cells[1, 1].Value = "Quantity";
                ws3.Cells[1, 2].Value = "Expanded Uncertainty";
                for (int i = 0; i < reg.Quantities.Count; i++)
                {
                    ws3.Cells[i + 2, 1].Value = reg.Quantities[i];
                    ws3.Cells[i + 2, 2].Value = reg.ExpandedUncertainies[i];
                }
                ws3.Cells[3 + reg.Quantities.Count, 1].Value = "Slope";
                ws3.Cells[3 + reg.Quantities.Count, 2].Value = reg.Slope;
                ws3.Cells[3 + reg.Quantities.Count+1, 1].Value = "Intercept";
                ws3.Cells[3 + reg.Quantities.Count + 1, 2].Value =reg.Intercept;

                counter++;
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
}