

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpRecoveryLocationRepository : GenericRepository<BcmFrpRecoveryLocation>,
       IBcmFrpRecoveryLocationRepository //BcmFrpRecoveryLocation 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpRecoveryLocationRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }
}

