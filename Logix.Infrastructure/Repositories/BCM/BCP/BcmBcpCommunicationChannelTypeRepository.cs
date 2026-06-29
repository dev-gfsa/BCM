using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpCommunicationChannelTypeRepository : GenericRepository<BcmBcpCommunicationChannelType>, IBcmBcpCommunicationChannelTypeRepository //BcpCommunicationChannelType 
    {
        public BcmBcpCommunicationChannelTypeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
