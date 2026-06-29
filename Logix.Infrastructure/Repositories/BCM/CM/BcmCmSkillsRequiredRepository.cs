using Logix.Application.Interfaces.IRepositories.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BcmCmSkillsRequiredRepository : GenericRepository<BcmCmSkillsRequired>, IBcmCmSkillsRequiredRepository
    {
       

        public BcmCmSkillsRequiredRepository(ApplicationDbContext context) : base(context)
        {
            
        }
    }
}