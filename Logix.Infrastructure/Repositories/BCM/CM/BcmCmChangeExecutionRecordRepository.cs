using Logix.Application.Interfaces.IRepositories.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BcmCmChangeExecutionRecordRepository : GenericRepository<BcmCmChangeExecutionRecord>, IBcmCmChangeExecutionRecordRepository
    {
        public BcmCmChangeExecutionRecordRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
