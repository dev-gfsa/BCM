

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpMediaCommunicationDuringCrisesRepository : GenericRepository<BcmWcpMediaCommunicationDuringCrises>,
       IBcmWcpMediaCommunicationDuringCrisesRepository //BcmWcpMediaCommunicationDuringCrises 
    {
        private readonly ApplicationDbContext context;
        public BcmWcpMediaCommunicationDuringCrisesRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }


}
