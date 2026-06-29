using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmCommitteeMemberProfile : Profile //CommitteeMember 
    {
        public BcmCommitteeMemberProfile()
        {
            CreateMap<BcmCommitteeMemberDto, BcmCommitteeMember>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCommitteeMemberAddDto, BcmCommitteeMember>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCommitteeMemberEditDto, BcmCommitteeMember>().ReverseMap();
        }
    }
}
