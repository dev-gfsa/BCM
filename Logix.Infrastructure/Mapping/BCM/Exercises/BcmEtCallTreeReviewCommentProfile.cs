using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public partial class BcmEtCallTreeReviewCommentProfile : Profile

    {
        public BcmEtCallTreeReviewCommentProfile()
        {
            CreateMap<BcmEtCallTreeReviewCommentDto, BcmEtCallTreeReviewComment>().ReverseMap();

            CreateMap<BcmEtCallTreeReviewCommentAddDto, BcmEtCallTreeReviewComment>().ReverseMap();

            CreateMap<BcmEtCallTreeReviewCommentEditDto, BcmEtCallTreeReviewComment>().ReverseMap();


        }


    }
}
