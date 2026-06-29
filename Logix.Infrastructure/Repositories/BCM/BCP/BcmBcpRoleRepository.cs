using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpRoleRepository : GenericRepository<BcmBcpRole>, IBcmBcpRoleRepository //BcpRole 
    {
        public BcmBcpRoleRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
