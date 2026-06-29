using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtTableTopMethodReviewCommentProfile : Profile

    {
        public BcmEtTableTopMethodReviewCommentProfile()
        {
            CreateMap<BcmEtTableTopMethodReviewCommentDto, BcmEtTableTopMethodReviewComment>().ReverseMap();

            CreateMap<BcmEtTableTopMethodReviewCommentAddDto, BcmEtTableTopMethodReviewComment>().ReverseMap();

            CreateMap<BcmEtTableTopMethodReviewCommentEditDto, BcmEtTableTopMethodReviewComment>().ReverseMap();


        }

    }


}
