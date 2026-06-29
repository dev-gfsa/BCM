using Logix.Application.Interfaces.IRepositories.BCM.COP;
using Logix.Domain.BCM.OCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.COP
{
    public class BcmCopServiceProviderBcpassessmentChecklistRepository : GenericRepository<BcmCopServiceProviderBcpassessmentChecklist>, IBcmCopServiceProviderBcpassessmentChecklistRepository
    {
        private readonly ApplicationDbContext context;

        public BcmCopServiceProviderBcpassessmentChecklistRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
