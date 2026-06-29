using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCasueProfile : Profile

    {
        public BcmCmpCasueProfile()
        {
            CreateMap<BcmCmpCasueDto, BcmCmpCasue>().ReverseMap();

            CreateMap<BcmCmpCasueAddDto, BcmCmpCasue>().ReverseMap();

            CreateMap<BcmCmpCasueEditDto, BcmCmpCasue>().ReverseMap();


        }

    }


}
