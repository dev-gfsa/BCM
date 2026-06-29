using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapTrainingscheduleRepository : GenericRepository<BcmIapTrainingschedule>, IBcmIapTrainingscheduleRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapTrainingscheduleRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
