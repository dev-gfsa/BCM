using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmSocialMediaProfile : Profile //BcmSocialMedia 
    {
        public BcmSocialMediaProfile()
        {
            CreateMap<BcmSocialMediaDto, BcmSocialMedia>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmSocialMediaAddDto, BcmSocialMedia>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmSocialMediaEditDto, BcmSocialMedia>().ReverseMap();
        }
    }


}

