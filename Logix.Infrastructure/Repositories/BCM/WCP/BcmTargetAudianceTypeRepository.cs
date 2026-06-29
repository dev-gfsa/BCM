

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{

    public class BcmTargetAudianceTypeRepository : GenericRepository<BcmTargetAudianceType>, IBcmTargetAudianceTypeRepository //BcmTargetAudianceType 
    {
        public BcmTargetAudianceTypeRepository(ApplicationDbContext context) : base(context)
        {


        }
    }
}



