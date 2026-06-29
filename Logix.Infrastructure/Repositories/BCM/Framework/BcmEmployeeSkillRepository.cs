using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmEmployeeSkillRepository : GenericRepository<BcmEmployeeSkill>, IBcmEmployeeSkillRepository //EmployeeSkill 
    {
        public BcmEmployeeSkillRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
