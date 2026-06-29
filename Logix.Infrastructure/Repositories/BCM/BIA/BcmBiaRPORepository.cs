using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaRPORepository : GenericRepository<BcmBiaRPO>, IBcmBiaRPORepository //BiaRPO 
    {
        public BcmBiaRPORepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
