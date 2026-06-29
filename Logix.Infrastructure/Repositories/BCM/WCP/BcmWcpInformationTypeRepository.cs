

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpInformationTypeRepository : GenericRepository<BcmWcpInformationType>, IBcmWcpInformationTypeRepository //BcmWcpInformationType 
    {
        public BcmWcpInformationTypeRepository(ApplicationDbContext context) : base(context)
        {


        }
    }


}
