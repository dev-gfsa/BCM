using AutoMapper;
using Logix.Application.DTOs.BCM.ATP;
using Logix.Domain.BCM.ATP;

namespace Logix.Infrastructure.Mapping.BCM.ATP
{
    public class BcmAtpTrainingProfile : Profile
    {
        public BcmAtpTrainingProfile()
        {
            CreateMap<BcmAtpTrainingDto, BcmAtpTraining>().ReverseMap();
            CreateMap<BcmAtpTrainingEditDto, BcmAtpTraining>().ReverseMap();
            CreateMap<BcmAtpTrainingEditDto, BcmAtpTrainingDto>().ReverseMap();
        }
    }
}
