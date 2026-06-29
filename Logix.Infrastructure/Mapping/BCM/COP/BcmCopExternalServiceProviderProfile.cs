using AutoMapper;
using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.OCP;

namespace Logix.Infrastructure.Mapping.BCM.cop
{
    public class BcmCopExternalServiceProviderProfile : Profile
    {
        public BcmCopExternalServiceProviderProfile()
        {
            CreateMap<BcmCopExternalServiceProviderDto, BcmCopExternalServiceProvider>().ReverseMap();
            CreateMap<BcmCopExternalServiceProviderEditDto, BcmCopExternalServiceProvider>().ReverseMap();
            CreateMap<BcmCopExternalServiceProviderEditDto, BcmCopExternalServiceProviderDto>().ReverseMap();
        }
    }
}
