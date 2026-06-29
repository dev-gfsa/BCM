using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpResponsiblePartyTypeRepository : GenericRepository<BcmBcpResponsiblePartyType>, IBcmBcpResponsiblePartyTypeRepository //BcpResponsiblePartyType 
    {
        public BcmBcpResponsiblePartyTypeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
