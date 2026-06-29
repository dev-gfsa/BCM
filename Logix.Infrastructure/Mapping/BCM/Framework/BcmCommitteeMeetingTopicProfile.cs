using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmCommitteeMeetingTopicProfile : Profile //CommitteeMeetingTopic 
    {
        public BcmCommitteeMeetingTopicProfile()
        {
            CreateMap<BcmCommitteeMeetingTopicDto, BcmCommitteeMeetingTopic>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCommitteeMeetingTopicAddDto, BcmCommitteeMeetingTopic>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCommitteeMeetingTopicEditDto, BcmCommitteeMeetingTopic>().ReverseMap();
        }
    }
}
