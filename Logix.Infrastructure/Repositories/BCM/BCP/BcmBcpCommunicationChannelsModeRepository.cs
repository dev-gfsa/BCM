using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpCommunicationChannelsModeRepository : GenericRepository<BcmBcpCommunicationChannelsMode>, IBcmBcpCommunicationChannelsModeRepository //BcmBcpCommunicationChannelsMode 
    {
        public BcmBcpCommunicationChannelsModeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
