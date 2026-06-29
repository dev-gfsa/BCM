using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmPlansProfile : Profile
    {
        public BcmPlansProfile()
        {

            CreateMap<BcmPlansDto, BcmPlans>().ReverseMap();
            CreateMap<BcmPlansEditDto, BcmPlans>().ReverseMap();
        }
    }
}
