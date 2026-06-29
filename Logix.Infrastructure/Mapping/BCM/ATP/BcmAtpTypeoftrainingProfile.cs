using AutoMapper;
using Logix.Application.DTOs.BCM.ATP;
using Logix.Domain.BCM.ATP;

namespace Logix.Infrastructure.Mapping.BCM.ATP
{
    public class BcmAtpTypeoftrainingProfile : Profile
    {
        public BcmAtpTypeoftrainingProfile()
        {
            CreateMap<BcmAtpTypeoftrainingDto, BcmAtpTypeoftraining>().ReverseMap();
            CreateMap<BcmAtpTypeoftrainingEditDto, BcmAtpTypeoftraining>().ReverseMap();
            CreateMap<BcmAtpTypeoftrainingEditDto, BcmAtpTypeoftrainingDto>().ReverseMap();
        }
    }
}
