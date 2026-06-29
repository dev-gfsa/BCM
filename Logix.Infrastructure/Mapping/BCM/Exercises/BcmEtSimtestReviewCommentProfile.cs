using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtSimtestReviewCommentProfile : Profile

    {
        public BcmEtSimtestReviewCommentProfile()
        {
            CreateMap<BcmEtSimtestReviewCommentDto, BcmEtSimtestReviewComment>().ReverseMap();

            CreateMap<BcmEtSimtestReviewCommentAddDto, BcmEtSimtestReviewComment>().ReverseMap();

            CreateMap<BcmEtSimtestReviewCommentEditDto, BcmEtSimtestReviewComment>().ReverseMap();


        }

    }



}
