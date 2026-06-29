using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmITServiceAppRepository : GenericRepository<BcmITServiceApp>, IBcmITServiceAppRepository //ITServiceApp 
    {
        public BcmITServiceAppRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
