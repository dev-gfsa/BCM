using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapAuditCheckListProfile : Profile
    {
        public BcmIapAuditCheckListProfile()
        {
            CreateMap<BcmIapAuditCheckListDto, BcmIapAuditCheckList>().ReverseMap();
            CreateMap<BcmIapAuditCheckListEditDto, BcmIapAuditCheckList>().ReverseMap();
            CreateMap<BcmIapAuditCheckListEditDto, BcmIapAuditCheckListDto>().ReverseMap();
        }
    }
}
