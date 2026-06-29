
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtCheckListExerciseMethodRepository : GenericRepository<BcmEtCheckListExerciseMethod>, IBcmEtCheckListExerciseMethodRepository

    {
        public BcmEtCheckListExerciseMethodRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



