using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpApproverProfile : Profile
    {
        public BcmItdrpApproverProfile()
        {
            CreateMap<BcmItdrpApproverDto, BcmItdrpApprover>().ReverseMap();
            CreateMap<BcmItdrpApproverEditDto, BcmItdrpApprover>().ReverseMap();
            CreateMap<BcmItdrpApproverEditDto, BcmItdrpApproverDto>().ReverseMap();
        }
    }
}
