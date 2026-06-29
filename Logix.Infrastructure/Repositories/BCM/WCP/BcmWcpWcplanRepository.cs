

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpWcplanRepository : GenericRepository<BcmWcpWcplan>, IBcmWcpWcplanRepository //BcmWcpWcplan 
    {
        public BcmWcpWcplanRepository(ApplicationDbContext context) : base(context)
        {


        }
    }


}
