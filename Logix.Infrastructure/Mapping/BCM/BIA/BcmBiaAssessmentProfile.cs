using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaAssessmentProfile : Profile //BiaAssessment 
    {
        public BcmBiaAssessmentProfile()
        {
            CreateMap<BcmBiaAssessmentDto, BcmBiaAssessment>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaAssessmentAddDto, BcmBiaAssessment>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaAssessmentEditDto, BcmBiaAssessment>().ReverseMap();
        }
    }
}
