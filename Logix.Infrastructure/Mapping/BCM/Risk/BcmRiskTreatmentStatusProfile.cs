using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskTreatmentStatusProfile : Profile
    {
        public BcmRiskTreatmentStatusProfile()
        {
            CreateMap<BcmRiskTreatmentStatusDto, BcmRiskTreatmentStatus>().ReverseMap();
            CreateMap<BcmRiskTreatmentStatusEditDto, BcmRiskTreatmentStatus>().ReverseMap();
            CreateMap<BcmRiskTreatmentStatusEditDto, BcmRiskTreatmentStatusDto>().ReverseMap();
        }
    }
}
