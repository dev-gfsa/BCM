using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpDamageAssetAssessmentProfile : Profile

    {
        public BcmCmpDamageAssetAssessmentProfile()
        {
            CreateMap<BcmCmpDamageAssetAssessmentDto, BcmCmpDamageAssetAssessment>().ReverseMap();

            CreateMap<BcmCmpDamageAssetAssessmentAddDto, BcmCmpDamageAssetAssessment>().ReverseMap();

            CreateMap<BcmCmpDamageAssetAssessmentEditDto, BcmCmpDamageAssetAssessment>().ReverseMap();


        }

    }


}
