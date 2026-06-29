using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrThreatsRiskAssessmentProfile : Profile //BcmCrThreatsRiskAssessment 
    {
        public BcmCrThreatsRiskAssessmentProfile()
        {
            CreateMap<BcmCrThreatsRiskAssessmentDto, BcmCrThreatsRiskAssessment>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrThreatsRiskAssessmentAddDto, BcmCrThreatsRiskAssessment>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrThreatsRiskAssessmentEditDto, BcmCrThreatsRiskAssessment>().ReverseMap();
        }
    }
}
