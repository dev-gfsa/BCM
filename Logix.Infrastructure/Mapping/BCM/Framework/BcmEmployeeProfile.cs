using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmEmployeeProfile : Profile //Employee 
    {
        public BcmEmployeeProfile()
        {
            CreateMap<BcmEmployeeDto, BcmEmployee>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmEmployeeAddDto, BcmEmployee>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmEmployeeEditDto, BcmEmployee>().ReverseMap();
        }
    }
}
