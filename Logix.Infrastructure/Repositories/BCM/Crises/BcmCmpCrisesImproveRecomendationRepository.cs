using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpCrisesImproveRecomendationRepository : GenericRepository<BcmCmpCrisesImproveRecomendation>, IBcmCmpCrisesImproveRecomendationRepository

    {
        public BcmCmpCrisesImproveRecomendationRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
