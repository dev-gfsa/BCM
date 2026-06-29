using Logix.Application.Interfaces.IRepositories.BCM.ATP;
using Logix.Domain.BCM.ATP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ATP
{
    public class BcmAtpTypeoftrainingRepository : GenericRepository<BcmAtpTypeoftraining>, IBcmAtpTypeoftrainingRepository
    {
        private readonly ApplicationDbContext context;

        public BcmAtpTypeoftrainingRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
