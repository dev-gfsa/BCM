using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpServicesAttributeProfile : Profile
    {
        public BcmItdrpServicesAttributeProfile()
        {
            CreateMap<BcmItdrpServicesAttributeDto, BcmItdrpServicesAttribute>().ReverseMap();
            CreateMap<BcmItdrpServicesAttributeEditDto, BcmItdrpServicesAttribute>().ReverseMap();
            CreateMap<BcmItdrpServicesAttributeEditDto, BcmItdrpServicesAttributeDto>().ReverseMap();
        }
    }
}
