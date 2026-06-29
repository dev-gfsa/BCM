

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpResourcesRequiredRepository : GenericRepository<BcmFrpResourcesRequired>,
        IBcmFrpResourcesRequiredRepository //BcmFrpResourcesRequired 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpResourcesRequiredRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }
}
