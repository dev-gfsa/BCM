using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpPlanCommunicationChannelRepository : GenericRepository<BcmBcpPlanCommunicationChannel>, IBcmBcpPlanCommunicationChannelRepository //BcpPlanCommunicationChannel 
    {
        public BcmBcpPlanCommunicationChannelRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
