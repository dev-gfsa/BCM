using AutoMapper;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Infrastructure.Mapping.BCM.MTX
{
    public class BcmMtxCompetenceMatrixProfile : Profile
    {
        public BcmMtxCompetenceMatrixProfile()
        {
            CreateMap<BcmMtxCompetenceMatrixDto, BcmMtxCompetenceMatrix>().ReverseMap();
            CreateMap<BcmMtxCompetenceMatrixEditDto, BcmMtxCompetenceMatrix>().ReverseMap();
            CreateMap<BcmMtxCompetenceMatrixEditDto, BcmMtxCompetenceMatrixDto>().ReverseMap();
        }
    }
}