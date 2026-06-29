using AutoMapper;

using Logix.Application.DTOs.Main;
using Logix.Domain.Main;

namespace Logix.Infrastructure.Mapping.Main
{
    public class InvestEmployeeProfile : Profile
    {
        public InvestEmployeeProfile()
        {
            //Mapping CreateDto To Entity
            CreateMap<InvestEmployeeDto, InvestEmployee>().ReverseMap();
            CreateMap<InvestEmployeeAddDto, InvestEmployee>().ReverseMap();
            CreateMap<InvestEmployeeAddDto, InvestEmployeeDto>().ReverseMap();
            CreateMap<InvestEmployeeEditDto, InvestEmployee>().ReverseMap();
            CreateMap<EmployeeFastAddDto, InvestEmployee>().ReverseMap();
            CreateMap<EmployeeFastAddDto, InvestEmployeeDto>().ReverseMap();


            // mapping For Some Customes Dto

        }
    }
}
