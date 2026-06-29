using Logix.Application.Interfaces.IRepositories.WF;
using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfStepsTransactionRepository : GenericRepository<WfStepsTransaction>, IWfStepsTransactionRepository
    {
        public WfStepsTransactionRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
