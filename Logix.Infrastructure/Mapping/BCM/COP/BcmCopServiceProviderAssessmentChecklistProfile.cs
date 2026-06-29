using AutoMapper;
using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.OCP;

namespace Logix.Infrastructure.Mapping.BCM.cop
{
    public class BcmCopServiceProviderAssessmentChecklistProfile : Profile
    {
        public BcmCopServiceProviderAssessmentChecklistProfile()
        {
            CreateMap<BcmCopServiceProviderAssessmentChecklistDto, BcmCopServiceProviderAssessmentChecklist>().ReverseMap();
            CreateMap<BcmCopServiceProviderAssessmentChecklistEditDto, BcmCopServiceProviderAssessmentChecklist>().ReverseMap();
            CreateMap<BcmCopServiceProviderAssessmentChecklistEditDto, BcmCopServiceProviderAssessmentChecklistDto>().ReverseMap();
        }
    }
}
