using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapFunctionDepartmentProfile : Profile
    {
        public BcmIapFunctionDepartmentProfile()
        {
            CreateMap<BcmIapFunctionDepartmentDto, BcmIapFunctionDepartment>().ReverseMap();
            CreateMap<BcmIapFunctionDepartmentEditDto, BcmIapFunctionDepartment>().ReverseMap();
            CreateMap<BcmIapFunctionDepartmentEditDto, BcmIapFunctionDepartmentDto>().ReverseMap();
        }
    }
}
