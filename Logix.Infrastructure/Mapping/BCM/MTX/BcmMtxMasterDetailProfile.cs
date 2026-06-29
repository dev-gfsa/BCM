using AutoMapper;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Infrastructure.Mapping.BCM.MTX
{
    public class BcmMtxMasterDetailProfile : Profile
    {
        public BcmMtxMasterDetailProfile()
        {
            CreateMap<BcmMtxMasterDetailDto, BcmMtxMasterDetail>().ReverseMap();
            CreateMap<BcmMtxMasterDetailEditDto, BcmMtxMasterDetail>().ReverseMap();
            CreateMap<BcmMtxMasterDetailEditDto, BcmMtxMasterDetailDto>().ReverseMap();
        }
    }
}