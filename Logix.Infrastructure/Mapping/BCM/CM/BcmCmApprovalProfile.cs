using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmApprovalProfile : Profile
    {
        public BcmCmApprovalProfile()
        {
            CreateMap<BcmCmApprovalDto, BcmCmApproval>().ReverseMap();
            CreateMap<BcmCmApprovalAddDto, BcmCmApproval>().ReverseMap();
            CreateMap<BcmCmApprovalEditDto, BcmCmApproval>().ReverseMap();
        }
    }
}
