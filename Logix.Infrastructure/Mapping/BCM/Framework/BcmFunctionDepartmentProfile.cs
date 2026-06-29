using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmFunctionDepartmentProfile : Profile //FunctionDepartment 
    {
        public BcmFunctionDepartmentProfile()
        {
            CreateMap<BcmFunctionDepartmentDto, BcmFunctionDepartment>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFunctionDepartmentAddDto, BcmFunctionDepartment>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFunctionDepartmentEditDto, BcmFunctionDepartment>().ReverseMap();
        }
    }
}
