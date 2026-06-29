using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpRecoveryTeamContactProfile : Profile
    {
        public BcmItdrpRecoveryTeamContactProfile()
        {
            CreateMap<BcmItdrpRecoveryTeamContactDto, BcmItdrpRecoveryTeamContact>().ReverseMap();
            CreateMap<BcmItdrpRecoveryTeamContactEditDto, BcmItdrpRecoveryTeamContact>().ReverseMap();
        }
    }
}
