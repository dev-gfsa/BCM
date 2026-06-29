using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaReviewerProfile : Profile //BiaReviewer 
    {
        public BcmBiaReviewerProfile()
        {
            CreateMap<BcmBiaReviewerDto, BcmBiaReviewer>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaReviewerAddDto, BcmBiaReviewer>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaReviewerEditDto, BcmBiaReviewer>().ReverseMap();
        }
    }
}
