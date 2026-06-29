using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmApplicationDepartmentProfile : Profile //ApplicationDepartment
    {
        public BcmApplicationDepartmentProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmApplicationDepartmentDto, BcmApplicationDepartment>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmApplicationDepartmentAddDto, BcmApplicationDepartment>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmApplicationDepartmentEditDto, BcmApplicationDepartment>().ReverseMap();
        }
    }
}
