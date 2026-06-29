

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpExternalCommunicationRepository : GenericRepository<BcmWcpExternalCommunication>,
      IBcmWcpExternalCommunicationRepository //BcmWcpExternalCommunication 
    {
        private readonly ApplicationDbContext context;
        public BcmWcpExternalCommunicationRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }


}
