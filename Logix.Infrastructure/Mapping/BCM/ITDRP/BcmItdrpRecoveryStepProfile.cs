using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpRecoveryStepProfile : Profile
    {
        public BcmItdrpRecoveryStepProfile()
        {
            CreateMap<BcmItdrpRecoveryStepDto, BcmItdrpRecoveryStep>().ReverseMap();
            CreateMap<BcmItdrpRecoveryStepEditDto, BcmItdrpRecoveryStep>().ReverseMap();
        }
    }
}
