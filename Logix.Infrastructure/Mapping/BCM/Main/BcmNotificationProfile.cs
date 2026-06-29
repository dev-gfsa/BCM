using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmNotificationProfile : Profile //Contact 
    {
        public BcmNotificationProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmNotificationDto, BcmNotification>().ReverseMap();
            CreateMap<BcmNotificationAddDto, BcmNotification>().ReverseMap();


        }
    }
}
