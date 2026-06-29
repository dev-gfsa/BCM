using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpReviewerProfile : Profile
    {
        public BcmItdrpReviewerProfile()
        {
            CreateMap<BcmItdrpReviewerDto, BcmItdrpReviewer>().ReverseMap();
            CreateMap<BcmItdrpReviewerEditDto, BcmItdrpReviewer>().ReverseMap();
            CreateMap<BcmItdrpReviewerEditDto, BcmItdrpReviewerDto>().ReverseMap();
        }
    }
}
