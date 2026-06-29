using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmEmployeeSkillProfile : Profile //EmployeeSkill 
    {
        public BcmEmployeeSkillProfile()
        {
            CreateMap<BcmEmployeeSkillDto, BcmEmployeeSkill>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmEmployeeSkillAddDto, BcmEmployeeSkill>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmEmployeeSkillEditDto, BcmEmployeeSkill>().ReverseMap();
        }
    }
}
