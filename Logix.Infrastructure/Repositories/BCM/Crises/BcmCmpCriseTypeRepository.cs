using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpCriseTypeRepository : GenericRepository<BcmCmpCriseType>, IBcmCmpCriseTypeRepository

    {
        public BcmCmpCriseTypeRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
