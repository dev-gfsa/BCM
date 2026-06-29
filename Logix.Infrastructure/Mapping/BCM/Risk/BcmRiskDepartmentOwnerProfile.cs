using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskDepartmentOwnerProfile : Profile
    {
        public BcmRiskDepartmentOwnerProfile()
        {
            CreateMap<BcmRiskDepartmentOwnerDto, BcmRiskDepartmentOwner>().ReverseMap();
            CreateMap<BcmRiskDepartmentOwnerEditDto, BcmRiskDepartmentOwner>().ReverseMap();
            CreateMap<BcmRiskDepartmentOwnerEditDto, BcmRiskDepartmentOwnerDto>().ReverseMap();
        }
    }
}
