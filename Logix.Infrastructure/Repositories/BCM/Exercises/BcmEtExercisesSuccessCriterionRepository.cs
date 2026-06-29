
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtExercisesSuccessCriterionRepository : GenericRepository<BcmEtExercisesSuccessCriterion>, IBcmEtExercisesSuccessCriterionRepository

    {
        public BcmEtExercisesSuccessCriterionRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



