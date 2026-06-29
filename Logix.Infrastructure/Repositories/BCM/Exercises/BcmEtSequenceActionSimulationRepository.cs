
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtSequenceActionSimulationRepository : GenericRepository<BcmEtSequenceActionSimulation>, IBcmEtSequenceActionSimulationRepository

    {
        public BcmEtSequenceActionSimulationRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



