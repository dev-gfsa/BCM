using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskInterestedPartyProfile : Profile
    {
        public BcmRiskInterestedPartyProfile()
        {
            CreateMap<BcmRiskInterestedPartyDto, BcmRiskInterestedParty>().ReverseMap();
            CreateMap<BcmRiskInterestedPartyEditDto, BcmRiskInterestedParty>().ReverseMap();
            CreateMap<BcmRiskInterestedPartyEditDto, BcmRiskInterestedPartyDto>().ReverseMap();
        }
    }
}
