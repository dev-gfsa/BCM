using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpCommunicationChannelsTargetAudianceTypeRepository : GenericRepository<BcmCmpCommunicationChannelsTargetAudianceType>, IBcmCmpCommunicationChannelsTargetAudianceTypeRepository

    {
        public BcmCmpCommunicationChannelsTargetAudianceTypeRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
