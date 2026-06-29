using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmDepartmentProfile : Profile //Department 
    {
        public BcmDepartmentProfile()
        {
            CreateMap<BcmDepartmentDto, BcmDepartment>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmDepartmentAddDto, BcmDepartment>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmDepartmentEditDto, BcmDepartment>().ReverseMap();
        }
    }
}
