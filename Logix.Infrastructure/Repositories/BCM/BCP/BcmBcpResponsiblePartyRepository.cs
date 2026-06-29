using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpResponsiblePartyRepository : GenericRepository<BcmBcpResponsibleParty>, IBcmBcpResponsiblePartyRepository //BcmBcpResponsibleParty 
    {
        public BcmBcpResponsiblePartyRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
