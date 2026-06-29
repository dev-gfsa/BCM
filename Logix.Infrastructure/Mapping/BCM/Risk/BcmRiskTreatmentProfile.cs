using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskTreatmentProfile : Profile
    {
        public BcmRiskTreatmentProfile()
        {
            CreateMap<BcmRiskTreatmentDto, BcmRiskTreatment>().ReverseMap();
            CreateMap<BcmRiskTreatmentEditDto, BcmRiskTreatment>().ReverseMap();
            CreateMap<BcmRiskTreatmentEditDto, BcmRiskTreatmentDto>().ReverseMap();
        }
    }
}
