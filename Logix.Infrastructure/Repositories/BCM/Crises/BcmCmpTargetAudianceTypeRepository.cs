using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpTargetAudianceTypeRepository : GenericRepository<BcmCmpTargetAudianceType>, IBcmCmpTargetAudianceTypeRepository

    {
        public BcmCmpTargetAudianceTypeRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
