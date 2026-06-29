using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpQualitativeAssessmentCheckListItemProfile : Profile

    {
        public BcmCmpQualitativeAssessmentCheckListItemProfile()
        {
            CreateMap<BcmCmpQualitativeAssessmentCheckListItemDto, BcmCmpQualitativeAssessmentCheckListItem>().ReverseMap();

            CreateMap<BcmCmpQualitativeAssessmentCheckListItemAddDto, BcmCmpQualitativeAssessmentCheckListItem>().ReverseMap();

            CreateMap<BcmCmpQualitativeAssessmentCheckListItemEditDto, BcmCmpQualitativeAssessmentCheckListItem>().ReverseMap();


        }

    }


}
