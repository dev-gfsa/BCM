using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmObjectiveMeasureDepartmentProfile : Profile //ObjectiveMeasureDepartment 
    {
        public BcmObjectiveMeasureDepartmentProfile()
        {
            CreateMap<BcmObjectiveMeasureDepartmentDto, BcmObjectiveMeasureDepartment>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmObjectiveMeasureDepartmentAddDto, BcmObjectiveMeasureDepartment>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmObjectiveMeasureDepartmentEditDto, BcmObjectiveMeasureDepartment>().ReverseMap();
        }
    }
}
