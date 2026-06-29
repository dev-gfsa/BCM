using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpTestsExerciseRepository : GenericRepository<BcmCmpTestsExercise>, IBcmCmpTestsExerciseRepository

    {
        public BcmCmpTestsExerciseRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
