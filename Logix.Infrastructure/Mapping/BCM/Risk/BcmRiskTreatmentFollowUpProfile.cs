using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskTreatmentFollowUpProfile : Profile
    {
        public BcmRiskTreatmentFollowUpProfile()
        {
            CreateMap<BcmRiskTreatmentFollowUpDto, BcmRiskTreatmentFollowUp>().ReverseMap();
            CreateMap<BcmRiskTreatmentFollowUpEditDto, BcmRiskTreatmentFollowUp>().ReverseMap();
            CreateMap<BcmRiskTreatmentFollowUpEditDto, BcmRiskTreatmentFollowUpDto>().ReverseMap();
        }
    }
}
