

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmModeOfCommunicationRepository : GenericRepository<BcmModeOfCommunication>, IBcmModeOfCommunicationRepository //BcmModeOfCommunication 
    {
        public BcmModeOfCommunicationRepository(ApplicationDbContext context) : base(context)
        {


        }
    }
}
