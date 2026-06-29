
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtCheckListExerciseChangeRecommendationRepository : GenericRepository<BcmEtCheckListExerciseChangeRecommendation>, IBcmEtCheckListExerciseChangeRecommendationRepository

    {
        public BcmEtCheckListExerciseChangeRecommendationRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



