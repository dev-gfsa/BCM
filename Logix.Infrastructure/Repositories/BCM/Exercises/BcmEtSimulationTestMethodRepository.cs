
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtSimulationTestMethodRepository : GenericRepository<BcmEtSimulationTestMethod>, IBcmEtSimulationTestMethodRepository

    {
        public BcmEtSimulationTestMethodRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



