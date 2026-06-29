using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmEmployeePositionProfile : Profile //EmployeePosition 
    {
        public BcmEmployeePositionProfile()
        {
            CreateMap<BcmEmployeePositionDto, BcmEmployeePosition>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmEmployeePositionAddDto, BcmEmployeePosition>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmEmployeePositionEditDto, BcmEmployeePosition>().ReverseMap();
        }
    }
}
