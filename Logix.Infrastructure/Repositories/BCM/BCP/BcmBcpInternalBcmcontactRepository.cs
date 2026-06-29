using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpInternalBcmcontactRepository : GenericRepository<BcmBcpInternalBcmcontact>, IBcmBcpInternalBcmcontactRepository //BcmBcpInitialResponse 
    {
        public BcmBcpInternalBcmcontactRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
