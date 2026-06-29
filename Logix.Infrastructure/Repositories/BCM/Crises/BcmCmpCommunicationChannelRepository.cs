using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpCommunicationChannelRepository : GenericRepository<BcmCmpCommunicationChannel>, IBcmCmpCommunicationChannelRepository

    {
        public BcmCmpCommunicationChannelRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
