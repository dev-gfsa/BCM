using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmSkillRepository : GenericRepository<BcmSkill>, IBcmSkillRepository
    {
        public BcmSkillRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
