using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskTreatmentSupportingDocProfile : Profile
    {
        public BcmRiskTreatmentSupportingDocProfile()
        {
            CreateMap<BcmRiskTreatmentSupportingDocDto, BcmRiskTreatmentSupportingDoc>().ReverseMap();
            CreateMap<BcmRiskTreatmentSupportingDocEditDto, BcmRiskTreatmentSupportingDoc>().ReverseMap();
            CreateMap<BcmRiskTreatmentSupportingDocEditDto, BcmRiskTreatmentSupportingDocDto>().ReverseMap();
        }
    }
}
