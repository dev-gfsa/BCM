
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtCallTreeExerciseMethodRepository : GenericRepository<BcmEtCallTreeExerciseMethod>, IBcmEtCallTreeExerciseMethodRepository

    {
        public BcmEtCallTreeExerciseMethodRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



