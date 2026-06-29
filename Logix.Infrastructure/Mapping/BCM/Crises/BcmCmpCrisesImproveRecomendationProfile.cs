using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCrisesImproveRecomendationProfile : Profile

    {
        public BcmCmpCrisesImproveRecomendationProfile()
        {
            CreateMap<BcmCmpCrisesImproveRecomendationDto, BcmCmpCrisesImproveRecomendation>().ReverseMap();

            CreateMap<BcmCmpCrisesImproveRecomendationAddDto, BcmCmpCrisesImproveRecomendation>().ReverseMap();

            CreateMap<BcmCmpCrisesImproveRecomendationEditDto, BcmCmpCrisesImproveRecomendation>().ReverseMap();


        }

    }


}
