using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpQualitativeAssessmentCheckListProfile : Profile

    {
        public BcmCmpQualitativeAssessmentCheckListProfile()
        {
            CreateMap<BcmCmpQualitativeAssessmentCheckListDto, BcmCmpQualitativeAssessmentCheckList>().ReverseMap();

            CreateMap<BcmCmpQualitativeAssessmentCheckListAddDto, BcmCmpQualitativeAssessmentCheckList>().ReverseMap();

            CreateMap<BcmCmpQualitativeAssessmentCheckListEditDto, BcmCmpQualitativeAssessmentCheckList>().ReverseMap();


        }

    }


}
