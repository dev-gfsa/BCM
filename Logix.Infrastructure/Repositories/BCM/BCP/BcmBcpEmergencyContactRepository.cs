using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpEmergencyContactRepository : GenericRepository<BcmBcpEmergencyContact>, IBcmBcpEmergencyContactRepository //BcpCommunicationChannelType 
    {
        public BcmBcpEmergencyContactRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
