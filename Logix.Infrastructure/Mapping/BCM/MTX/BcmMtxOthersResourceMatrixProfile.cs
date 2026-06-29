using AutoMapper;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Infrastructure.Mapping.BCM.MTX
{
    public class BcmMtxOthersResourceMatrixProfile : Profile
    {
        public BcmMtxOthersResourceMatrixProfile()
        {
            CreateMap<BcmMtxOthersResourceMatrixDto, BcmMtxOthersResourceMatrix>().ReverseMap();
            CreateMap<BcmMtxOthersResourceMatrixEditDto, BcmMtxOthersResourceMatrix>().ReverseMap();
            CreateMap<BcmMtxOthersResourceMatrixEditDto, BcmMtxOthersResourceMatrixDto>().ReverseMap();
        }
    }
}