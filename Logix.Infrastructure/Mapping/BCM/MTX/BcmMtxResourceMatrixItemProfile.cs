using AutoMapper;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Infrastructure.Mapping.BCM.MTX
{
    public class BcmMtxResourceMatrixItemProfile : Profile
    {
        public BcmMtxResourceMatrixItemProfile()
        {
            CreateMap<BcmMtxResourceMatrixItemDto, BcmMtxResourceMatrixItem>().ReverseMap();
            CreateMap<BcmMtxResourceMatrixItemEditDto, BcmMtxResourceMatrixItem>().ReverseMap();
            CreateMap<BcmMtxResourceMatrixItemEditDto, BcmMtxResourceMatrixItemDto>().ReverseMap();
        }
    }
}