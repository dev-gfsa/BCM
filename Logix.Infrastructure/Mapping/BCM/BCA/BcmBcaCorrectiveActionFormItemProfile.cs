using AutoMapper;
using Logix.Application.DTOs.BCM.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Infrastructure.Mapping.IMP
{
    public class BcmBcaCorrectiveActionFormItemProfile : Profile
    {
        public BcmBcaCorrectiveActionFormItemProfile()
        {
            CreateMap<BcmBcaCorrectiveActionFormItemDto, BcmBcaCorrectiveActionFormItem>().ReverseMap();
            CreateMap<BcmBcaCorrectiveActionFormItemEditDto, BcmBcaCorrectiveActionFormItem>().ReverseMap();
            CreateMap<BcmBcaCorrectiveActionFormItemEditDto, BcmBcaCorrectiveActionFormItemDto>().ReverseMap();
        }
    }
}
