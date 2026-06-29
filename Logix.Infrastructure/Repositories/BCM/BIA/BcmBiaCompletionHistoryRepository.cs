using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaCompletionHistoryRepository : GenericRepository<BcmBiaCompletionHistory>, IBcmBiaCompletionHistoryRepository //BiaCompletionHistory 
    {
        public BcmBiaCompletionHistoryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
