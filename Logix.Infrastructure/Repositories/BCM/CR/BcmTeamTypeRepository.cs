using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmTeamTypeRepository : GenericRepository<BcmTeamType>, IBcmTeamTypeRepository //BcmTeamType 
    {
        public BcmTeamTypeRepository(ApplicationDbContext context) : base(context)
        {


        }
    }
}
