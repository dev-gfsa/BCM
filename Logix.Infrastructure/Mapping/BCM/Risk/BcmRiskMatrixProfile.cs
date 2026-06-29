using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskMatrixProfile : Profile
    {
        public BcmRiskMatrixProfile()
        {
            CreateMap<BcmRiskMatrixDto, BcmRiskMatrix>().ReverseMap();
            CreateMap<BcmRiskMatrixEditDto, BcmRiskMatrix>().ReverseMap();
            CreateMap<BcmRiskMatrixEditDto, BcmRiskMatrixDto>().ReverseMap();
        }
    }
}
