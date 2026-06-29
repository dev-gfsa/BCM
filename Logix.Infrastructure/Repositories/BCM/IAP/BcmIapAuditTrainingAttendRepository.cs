using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapAuditTrainingAttendRepository : GenericRepository<BcmIapAuditTrainingAttend>, IBcmIapAuditTrainingAttendRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapAuditTrainingAttendRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
