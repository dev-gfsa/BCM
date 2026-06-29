

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpRecordsFileRepository : GenericRepository<BcmFrpRecordsFile>, IBcmFrpRecordsFileRepository
    //BcmFrpRecordsFile 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpRecordsFileRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }
}
