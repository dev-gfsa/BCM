using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmPlansTypeRepository : GenericRepository<BcmPlansType>, IBcmPlansTypeRepository //BcmPlansType 
    {
        public BcmPlansTypeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
