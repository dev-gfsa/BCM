using AutoMapper;
using Logix.Application.DTOs.BCM.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Infrastructure.Mapping.IMP
{
    public class BcmBcaCorrectiveActionFormProfile : Profile
    {
        public BcmBcaCorrectiveActionFormProfile()
        {
            CreateMap<BcmBcaCorrectiveActionFormDto, BcmBcaCorrectiveActionForm>().ReverseMap();
            CreateMap<BcmBcaCorrectiveActionFormEditDto, BcmBcaCorrectiveActionForm>().ReverseMap();
            //CreateMap<BcmBcaCorrectiveActionFormEditDto, BcmBcaCorrectiveActionFormDto>().ReverseMap();
        }
    }
}
