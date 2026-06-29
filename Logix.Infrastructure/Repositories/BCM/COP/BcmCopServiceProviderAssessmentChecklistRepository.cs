using Logix.Application.Interfaces.IRepositories.BCM.COP;
using Logix.Domain.BCM.OCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.COP
{
    public class BcmCopServiceProviderAssessmentChecklistRepository : GenericRepository<BcmCopServiceProviderAssessmentChecklist>, IBcmCopServiceProviderAssessmentChecklistRepository
    {
        private readonly ApplicationDbContext context;

        public BcmCopServiceProviderAssessmentChecklistRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
