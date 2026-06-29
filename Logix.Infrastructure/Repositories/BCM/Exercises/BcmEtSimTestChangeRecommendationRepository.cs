
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtSimTestChangeRecommendationRepository : GenericRepository<BcmEtSimTestChangeRecommendation>, IBcmEtSimTestChangeRecommendationRepository

    {
        public BcmEtSimTestChangeRecommendationRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



