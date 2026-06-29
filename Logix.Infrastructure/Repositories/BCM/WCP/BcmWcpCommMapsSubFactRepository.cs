

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpCommMapsSubFactRepository : GenericRepository<BcmWcpCommMapsSubFact>,
      IBcmWcpCommMapsSubFactRepository //BcmWcpCommMapsSubFact 
    {
        private readonly ApplicationDbContext context;
        public BcmWcpCommMapsSubFactRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
    }


}
