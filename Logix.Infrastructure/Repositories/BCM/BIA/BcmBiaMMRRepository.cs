using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaMMRRepository : GenericRepository<BcmBiaMMR>, IBcmBiaMMRRepository //BiaMMR 
    {
        public BcmBiaMMRRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
