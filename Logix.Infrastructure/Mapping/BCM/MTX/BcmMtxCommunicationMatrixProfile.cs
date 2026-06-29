using AutoMapper;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Infrastructure.Mapping.BCM.MTX
{
    public class BcmMtxCommunicationMatrixProfile : Profile
    {
        public BcmMtxCommunicationMatrixProfile()
        {
            CreateMap<BcmMtxCommunicationMatrixDto, BcmMtxCommunicationMatrix>().ReverseMap();
            CreateMap<BcmMtxCommunicationMatrixEditDto, BcmMtxCommunicationMatrix>().ReverseMap();
            CreateMap<BcmMtxCommunicationMatrixEditDto, BcmMtxCommunicationMatrixDto>().ReverseMap();
        }
    }
}