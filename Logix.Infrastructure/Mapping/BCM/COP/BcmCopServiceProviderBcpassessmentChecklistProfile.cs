using AutoMapper;
using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.OCP;

namespace Logix.Infrastructure.Mapping.BCM.COP
{
    public class BcmCopServiceProviderBcpassessmentChecklistProfile : Profile
    {
        public BcmCopServiceProviderBcpassessmentChecklistProfile()
        {
            CreateMap<BcmCopServiceProviderBcpassessmentChecklistDto, BcmCopServiceProviderBcpassessmentChecklist>().ReverseMap();
            CreateMap<BcmCopServiceProviderBcpassessmentChecklistEditDto, BcmCopServiceProviderBcpassessmentChecklist>().ReverseMap();
            CreateMap<BcmCopServiceProviderBcpassessmentChecklistEditDto, BcmCopServiceProviderBcpassessmentChecklistDto>().ReverseMap();
        }
    }
}
