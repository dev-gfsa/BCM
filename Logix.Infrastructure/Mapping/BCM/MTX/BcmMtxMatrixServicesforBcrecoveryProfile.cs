using AutoMapper;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Infrastructure.Mapping.BCM.MTX
{
    public class BcmMtxMatrixServicesforBcrecoveryProfile : Profile
    {
        public BcmMtxMatrixServicesforBcrecoveryProfile()
        {
            CreateMap<BcmMtxMatrixServicesforBcrecoveryDto, BcmMtxMatrixServicesforBcrecovery>().ReverseMap();
            CreateMap<BcmMtxMatrixServicesforBcrecoveryEditDto, BcmMtxMatrixServicesforBcrecovery>().ReverseMap();
            CreateMap<BcmMtxMatrixServicesforBcrecoveryEditDto, BcmMtxMatrixServicesforBcrecoveryDto>().ReverseMap();
        }
    }
}