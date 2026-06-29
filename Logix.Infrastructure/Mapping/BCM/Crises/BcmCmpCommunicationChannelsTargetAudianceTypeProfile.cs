using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCommunicationChannelsTargetAudianceTypeProfile : Profile

    {
        public BcmCmpCommunicationChannelsTargetAudianceTypeProfile()
        {
            CreateMap<BcmCmpCommunicationChannelsTargetAudianceTypeAddDto, BcmCmpCommunicationChannelsTargetAudianceType>().ReverseMap();

            CreateMap<BcmCmpCommunicationChannelsTargetAudianceTypeEditDto, BcmCmpCommunicationChannelsTargetAudianceType>().ReverseMap();

            CreateMap<BcmCmpCommunicationChannelsTargetAudianceTypeDto, BcmCmpCommunicationChannelsTargetAudianceType>().ReverseMap();


        }

    }


}
