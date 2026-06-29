using Logix.Application.Interfaces.IRepositories.BCM.ATP;
using Logix.Domain.BCM.ATP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ATP
{
    public class BcmAtpTrainingRepository : GenericRepository<BcmAtpTraining>, IBcmAtpTrainingRepository
    {
        private readonly ApplicationDbContext context;

        public BcmAtpTrainingRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
