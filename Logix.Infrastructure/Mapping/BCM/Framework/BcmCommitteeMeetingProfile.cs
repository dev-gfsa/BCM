using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmCommitteeMeetingProfile : Profile //CommitteeMeeting 
    {
        public BcmCommitteeMeetingProfile()
        {
            CreateMap<BcmCommitteeMeetingDto, BcmCommitteeMeeting>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCommitteeMeetingAddDto, BcmCommitteeMeeting>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCommitteeMeetingEditDto, BcmCommitteeMeeting>().ReverseMap();
        }
    }
}
