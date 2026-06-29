
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtCallTreeExerciseListBRepository : GenericRepository<BcmEtCallTreeExerciseListB>, IBcmEtCallTreeExerciseListBRepository

    {
        public BcmEtCallTreeExerciseListBRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



