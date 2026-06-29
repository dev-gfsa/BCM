

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpCommunicationMapRepository : GenericRepository<BcmWcpCommunicationMap>,
       IBcmWcpCommunicationMapRepository //BcmWcpCommunicationMap 
    {
        private readonly ApplicationDbContext context;
        public BcmWcpCommunicationMapRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }


}
