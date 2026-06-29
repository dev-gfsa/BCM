using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmCommitteeMeetingMinuteProfile : Profile //CommitteeMeetingMinute 
    {
        public BcmCommitteeMeetingMinuteProfile()
        {
            CreateMap<BcmCommitteeMeetingMinuteDto, BcmCommitteeMeetingMinute>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCommitteeMeetingMinuteAddDto, BcmCommitteeMeetingMinute>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCommitteeMeetingMinuteEditDto, BcmCommitteeMeetingMinute>().ReverseMap();
        }
    }
}
