using Logix.Application.Interfaces.IRepositories.WF;
using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfAppTypeTableRepository : GenericRepository<WfAppTypeTable>, IWfAppTypeTableRepository
    {
        public WfAppTypeTableRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
