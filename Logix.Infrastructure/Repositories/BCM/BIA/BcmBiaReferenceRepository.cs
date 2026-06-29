using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaReferenceRepository : GenericRepository<BcmBiaReference>, IBcmBiaReferenceRepository //BiaReference 
    {
        public BcmBiaReferenceRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
