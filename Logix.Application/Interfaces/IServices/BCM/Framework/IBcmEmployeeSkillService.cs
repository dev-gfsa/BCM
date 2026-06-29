using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmEmployeeSkillService : IGenericQueryService<BcmEmployeeSkillDto, BcmEmployeeSkill>, IGenericWriteService<BcmEmployeeSkillAddDto, BcmEmployeeSkillEditDto> //EmployeeSkill 
    {
    }

}
