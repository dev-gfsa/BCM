

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmMediaAgencyRepository : GenericRepository<BcmMediaAgency>, IBcmMediaAgencyRepository //BcmMediaAgency 
    {
        public BcmMediaAgencyRepository(ApplicationDbContext context) : base(context)
        {


        }
    }


}
