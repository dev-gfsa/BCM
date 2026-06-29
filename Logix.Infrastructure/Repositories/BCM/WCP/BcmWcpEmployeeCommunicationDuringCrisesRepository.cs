

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpEmployeeCommunicationDuringCrisesRepository : GenericRepository<BcmWcpEmployeeCommunicationDuringCrises>,
       IBcmWcpEmployeeCommunicationDuringCrisesRepository //BcmWcpEmployeeCommunicationDuringCrises 
    {

        public BcmWcpEmployeeCommunicationDuringCrisesRepository(ApplicationDbContext context) : base(context)
        {


        }

    }


}
