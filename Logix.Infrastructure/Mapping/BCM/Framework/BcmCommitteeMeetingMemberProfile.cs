using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmCommitteeMeetingMemberProfile : Profile //CommitteeMeetingMember 
    {
        public BcmCommitteeMeetingMemberProfile()
        {
            CreateMap<BcmCommitteeMeetingMemberDto, BcmCommitteeMeetingMember>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCommitteeMeetingMemberAddDto, BcmCommitteeMeetingMember>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCommitteeMeetingMemberEditDto, BcmCommitteeMeetingMember>().ReverseMap();
        }
    }
}
