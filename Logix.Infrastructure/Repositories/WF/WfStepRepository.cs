
using Logix.Application.Interfaces.IRepositories.WF;

using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfStepRepository : GenericRepository<WfStep>, IWfStepRepository
    {
        private readonly ApplicationDbContext _context;

        public WfStepRepository(ApplicationDbContext context) : base(context)
        {
            this._context = context;

        }
    }
}
