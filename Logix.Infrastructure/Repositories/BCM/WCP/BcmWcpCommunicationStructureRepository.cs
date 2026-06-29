

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpCommunicationStructureRepository : GenericRepository<BcmWcpCommunicationStructure>, IBcmWcpCommunicationStructureRepository //BcmWcpCommunicationStructure 
    {
        private readonly ApplicationDbContext context;
        public BcmWcpCommunicationStructureRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
    }


}
