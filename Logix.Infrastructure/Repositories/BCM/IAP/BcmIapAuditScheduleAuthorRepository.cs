using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapAuditScheduleAuthorRepository : GenericRepository<BcmIapAuditScheduleAuthor>, IBcmIapAuditScheduleAuthorRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapAuditScheduleAuthorRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
