using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmRequestProfile : Profile
    {
        public BcmCmRequestProfile()
        {
            CreateMap<BcmCmRequestDto, BcmCmRequest>().ReverseMap();
            CreateMap<BcmCmRequestAddDto, BcmCmRequest>().ReverseMap();
            CreateMap<BcmCmRequestEditDto, BcmCmRequest>().ReverseMap();
        }
    }
}
