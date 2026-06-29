using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaAuthorProfile : Profile //BiaAuthor 
    {
        public BcmBiaAuthorProfile()
        {
            CreateMap<BcmBiaAuthorDto, BcmBiaAuthor>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaAuthorAddDto, BcmBiaAuthor>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaAuthorEditDto, BcmBiaAuthor>().ReverseMap();
        }
    }
}
