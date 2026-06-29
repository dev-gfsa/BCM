using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmITServiceAppDepartmentProfile : Profile //ITServiceAppDepartment 
    {
        public BcmITServiceAppDepartmentProfile()
        {
            CreateMap<BcmITServiceAppDepartmentDto, BcmITServiceAppDepartment>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmITServiceAppDepartmentAddDto, BcmITServiceAppDepartment>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmITServiceAppDepartmentEditDto, BcmITServiceAppDepartment>().ReverseMap();
        }
    }
}
