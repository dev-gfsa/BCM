using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpImpcatedApplicationRepository : GenericRepository<BcmCmpImpcatedApplication>, IBcmCmpImpcatedApplicationRepository

    {
        public BcmCmpImpcatedApplicationRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
