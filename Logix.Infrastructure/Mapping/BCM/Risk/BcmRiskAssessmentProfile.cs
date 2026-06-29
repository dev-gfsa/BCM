using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskAssessmentProfile : Profile
    {
        public BcmRiskAssessmentProfile()
        {
            CreateMap<BcmRiskAssessmentDto, BcmRiskAssessment>().ReverseMap();
            CreateMap<BcmRiskAssessmentEditDto, BcmRiskAssessment>().ReverseMap();
            CreateMap<BcmRiskAssessmentEditDto, BcmRiskAssessmentDto>().ReverseMap();
        }
    }
}
