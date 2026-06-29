using AutoMapper;
using Logix.Application.DTOs.BCM.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Infrastructure.Mapping.IMP
{
    public class BcmBcaCorrectiveActionMeetingAttendanceProfile : Profile
    {
        public BcmBcaCorrectiveActionMeetingAttendanceProfile()
        {
            CreateMap<BcmBcaCorrectiveActionMeetingAttendanceDto, BcmBcaCorrectiveActionMeetingAttendance>().ReverseMap();
            CreateMap<BcmBcaCorrectiveActionMeetingAttendanceEditDto, BcmBcaCorrectiveActionMeetingAttendance>().ReverseMap();
            CreateMap<BcmBcaCorrectiveActionMeetingAttendanceEditDto, BcmBcaCorrectiveActionMeetingAttendanceDto>().ReverseMap();
        }
    }
}
