using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskRatingRepository : GenericRepository<BcmRiskRating>, IBcmRiskRatingRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskRatingRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
