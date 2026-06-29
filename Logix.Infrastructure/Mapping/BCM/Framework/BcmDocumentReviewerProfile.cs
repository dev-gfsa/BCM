using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmDocumentReviewerProfile : Profile //DocumentReviewer 
    {
        public BcmDocumentReviewerProfile()
        {
            CreateMap<BcmDocumentReviewerDto, BcmDocumentReviewer>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmDocumentReviewerAddDto, BcmDocumentReviewer>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmDocumentReviewerEditDto, BcmDocumentReviewer>().ReverseMap();
        }
    }
}
