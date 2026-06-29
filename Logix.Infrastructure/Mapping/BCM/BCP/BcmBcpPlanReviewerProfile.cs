using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpPlanReviewerProfile : Profile //BcpPlanReviewer 
    {
        public BcmBcpPlanReviewerProfile()
        {
            CreateMap<BcmBcpPlanReviewerDto, BcmBcpPlanReviewer>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpPlanReviewerAddDto, BcmBcpPlanReviewer>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpPlanReviewerEditDto, BcmBcpPlanReviewer>().ReverseMap();
        }
    }
}
