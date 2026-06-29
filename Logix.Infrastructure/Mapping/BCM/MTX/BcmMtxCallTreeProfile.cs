using AutoMapper;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Infrastructure.Mapping.BCM.MTX
{
    public class BcmMtxCallTreeProfile : Profile
    {
        public BcmMtxCallTreeProfile()
        {
            CreateMap<BcmMtxCallTreeDto, BcmMtxCallTree>().ReverseMap();
            CreateMap<BcmMtxCallTreeEditDto, BcmMtxCallTree>().ReverseMap();
            CreateMap<BcmMtxCallTreeEditDto, BcmMtxCallTreeDto>().ReverseMap();
        }
    }
}