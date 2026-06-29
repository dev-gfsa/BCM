

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpRegulatoryReportRepository : GenericRepository<BcmFrpRegulatoryReport>,
      IBcmFrpRegulatoryReportRepository //BcmFrpRegulatoryReport 
    {
        public BcmFrpRegulatoryReportRepository(ApplicationDbContext context) : base(context)
        {


        }

    }
}

