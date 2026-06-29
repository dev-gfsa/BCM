using AutoMapper;
using Logix.Application.DTOs.BCA;
using Logix.Domain.BCA;

namespace Logix.Infrastructure.Mapping.IMP
{
    public class BcmBcaImprovementActionPlanReviewerProfile : Profile
    {
        public BcmBcaImprovementActionPlanReviewerProfile()
        {
            CreateMap<BcmBcaImprovementActionPlanReviewerDto, BcmBcaImprovementActionPlanReviewer>().ReverseMap();
            CreateMap<BcmBcaImprovementActionPlanReviewerEditDto, BcmBcaImprovementActionPlanReviewer>().ReverseMap();
            CreateMap<BcmBcaImprovementActionPlanReviewerEditDto, BcmBcaImprovementActionPlanReviewerDto>().ReverseMap();
        }
    }
}
