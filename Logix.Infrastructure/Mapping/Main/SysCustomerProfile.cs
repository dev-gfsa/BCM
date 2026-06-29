using AutoMapper;
using Logix.Application.DTOs.Main;
using Logix.Domain.Main;

namespace Logix.Infrastructure.Mapping.Main
{
    public class SysCustomerProfile : Profile
    {
        public SysCustomerProfile()
        {
            //Mapping CreateDto To Entity
            CreateMap<SysCustomerDto, SysCustomer>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<SysCustomerEditDto, SysCustomer>().ReverseMap();
        }
    }
}
