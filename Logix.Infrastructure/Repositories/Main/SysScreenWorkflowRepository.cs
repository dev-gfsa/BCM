using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysScreenWorkflowRepository : GenericRepository<SysScreenWorkflow>, ISysScreenWorkflowRepository
    {
        public SysScreenWorkflowRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
