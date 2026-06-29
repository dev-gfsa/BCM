using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmRequestResourceRequirementProfile : Profile
    {
        public BcmCmRequestResourceRequirementProfile()
        {
            CreateMap<BcmCmRequestResourceRequirementDto, BcmCmRequestResourceRequirement>().ReverseMap();
            CreateMap<BcmCmRequestResourceRequirementAddDto, BcmCmRequestResourceRequirement>().ReverseMap();
            CreateMap<BcmCmRequestResourceRequirementEditDto, BcmCmRequestResourceRequirement>().ReverseMap();
        }
    }
}
