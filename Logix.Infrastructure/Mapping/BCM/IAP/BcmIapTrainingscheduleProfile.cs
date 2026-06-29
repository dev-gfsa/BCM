using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapTrainingscheduleProfile : Profile
    {
        public BcmIapTrainingscheduleProfile()
        {
            CreateMap<BcmIapTrainingscheduleDto, BcmIapTrainingschedule>().ReverseMap();
            CreateMap<BcmIapTrainingscheduleEditDto, BcmIapTrainingschedule>().ReverseMap();
            CreateMap<BcmIapTrainingscheduleEditDto, BcmIapTrainingscheduleDto>().ReverseMap();
        }
    }
}
