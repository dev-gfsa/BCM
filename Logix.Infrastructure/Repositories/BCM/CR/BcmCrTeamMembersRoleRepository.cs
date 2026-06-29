using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmTeamMembersRoleRepository : GenericRepository<BcmTeamMembersRole>, IBcmTeamMembersRoleRepository //BcmTeamMembersRole 
    {
        public BcmTeamMembersRoleRepository(ApplicationDbContext context) : base(context)
        {


        }
    }
}
