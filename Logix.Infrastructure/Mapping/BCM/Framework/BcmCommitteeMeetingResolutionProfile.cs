using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmCommitteeMeetingResolutionProfile : Profile //CommitteeMeetingResolution 
    {
        public BcmCommitteeMeetingResolutionProfile()
        {
            CreateMap<BcmCommitteeMeetingResolutionDto, BcmCommitteeMeetingResolution>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCommitteeMeetingResolutionAddDto, BcmCommitteeMeetingResolution>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCommitteeMeetingResolutionEditDto, BcmCommitteeMeetingResolution>().ReverseMap();
        }
    }
}
