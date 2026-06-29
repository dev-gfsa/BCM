using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmStagesRequestProfile : Profile
    {
        public BcmCmStagesRequestProfile()
        {
            CreateMap<BcmCmStagesRequestDto, BcmCmStagesRequest>().ReverseMap();
            CreateMap<BcmCmStagesRequestAddDto, BcmCmStagesRequest>().ReverseMap();
            CreateMap<BcmCmStagesRequestEditeDto, BcmCmStagesRequest>().ReverseMap();
        }
    }
}
