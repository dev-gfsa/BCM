using Logix.Application.Interfaces.IRepositories.WF;
using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfDynamicValueRepository : GenericRepository<WfDynamicValue>, IWfDynamicValueRepository
    {
        private readonly ApplicationDbContext _context;

        public WfDynamicValueRepository(ApplicationDbContext context) : base(context)
        {
            this._context = context;
        }

    }
}
