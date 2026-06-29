using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;


namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpImpcatedLocationsByEventRepository : GenericRepository<BcmCmpImpcatedLocationsByEvent>, IBcmCmpImpcatedLocationsByEventRepository
    {
        public BcmCmpImpcatedLocationsByEventRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
