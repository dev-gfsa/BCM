using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfStepsNotificationProfile : Profile
    {
        public WfStepsNotificationProfile()
        {
            CreateMap<WfStepsNotificationDto, WfStepsNotification>().ReverseMap();
            CreateMap<WfStepsNotificationEditDto, WfStepsNotification>().ReverseMap();
        }
    }
}
