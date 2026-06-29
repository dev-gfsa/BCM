using Logix.Application.Interfaces.IRepositories.WF;
using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfAppTypeRepository : GenericRepository<WfAppType>, IWfAppTypeRepository
    {
        public WfAppTypeRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
