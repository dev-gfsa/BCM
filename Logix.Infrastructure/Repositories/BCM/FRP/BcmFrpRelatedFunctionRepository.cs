

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpRelatedFunctionRepository : GenericRepository<BcmFrpRelatedFunction>,
       IBcmFrpRelatedFunctionRepository //BcmFrpRelatedFunction 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpRelatedFunctionRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }
}
