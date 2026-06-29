
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtCallTreeExerciseListumRepository : GenericRepository<BcmEtCallTreeExerciseListum>, IBcmEtCallTreeExerciseListumRepository

    {
        public BcmEtCallTreeExerciseListumRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



