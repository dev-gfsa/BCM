

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpRecordsDocRepository : GenericRepository<BcmWcpRecordsDoc>,
      IBcmWcpRecordsDocRepository //BcmWcpRecordsDoc 
    {

        public BcmWcpRecordsDocRepository(ApplicationDbContext context) : base(context)
        {


        }

    }


}
