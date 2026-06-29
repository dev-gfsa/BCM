using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaCompletionHistoryProfile : Profile //BiaCompletionHistory 
    {
        public BcmBiaCompletionHistoryProfile()
        {
            CreateMap<BcmBiaCompletionHistoryDto, BcmBiaCompletionHistory>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaCompletionHistoryAddDto, BcmBiaCompletionHistory>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaCompletionHistoryEditDto, BcmBiaCompletionHistory>().ReverseMap();
        }
    }
}
