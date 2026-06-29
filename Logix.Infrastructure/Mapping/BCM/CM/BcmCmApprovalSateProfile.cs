using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmApprovalSateProfile : Profile
    {
        public BcmCmApprovalSateProfile()
        {
            CreateMap<BcmCmApprovalSateDto, BcmCmApprovalSate>().ReverseMap();
            CreateMap<BcmCmApprovalSateAddDto, BcmCmApprovalSate>().ReverseMap();
            CreateMap<BcmCmApprovalSateEditDto, BcmCmApprovalSate>().ReverseMap();
        }
    }
}
