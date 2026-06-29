

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpCommunicationEntityRepository : GenericRepository<BcmWcpCommunicationEntity>,
       IBcmWcpCommunicationEntityRepository //BcmWcpCommunicationEntity 
    {
        private readonly ApplicationDbContext context;
        public BcmWcpCommunicationEntityRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
    }


}

