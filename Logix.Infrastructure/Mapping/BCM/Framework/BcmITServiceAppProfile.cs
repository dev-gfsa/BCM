using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmITServiceAppProfile : Profile //ITServiceApp 
    {
        public BcmITServiceAppProfile()
        {
            CreateMap<BcmITServiceAppDto, BcmITServiceApp>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmITServiceAppAddDto, BcmITServiceApp>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmITServiceAppEditDto, BcmITServiceApp>().ReverseMap();
        }
    }
}
