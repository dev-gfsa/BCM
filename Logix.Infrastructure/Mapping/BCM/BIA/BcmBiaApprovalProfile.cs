using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaApprovalProfile : Profile //BiaApproval 
    {
        public BcmBiaApprovalProfile()
        {
            CreateMap<BcmBiaApprovalDto, BcmBiaApproval>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaApprovalAddDto, BcmBiaApproval>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaApprovalEditDto, BcmBiaApproval>().ReverseMap();
        }
    }
}
