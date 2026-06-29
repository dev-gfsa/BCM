using Logix.Application.Interfaces.IRepositories.WF;
using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfStatusRepository : GenericRepository<WfStatus>, IWfStatusRepository
    {
        private readonly ApplicationDbContext _context;

        public WfStatusRepository(ApplicationDbContext context) : base(context)
        {
            this._context = context;
        }

    }
}
