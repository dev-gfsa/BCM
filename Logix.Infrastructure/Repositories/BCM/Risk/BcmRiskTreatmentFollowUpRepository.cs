using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskTreatmentFollowUpRepository : GenericRepository<BcmRiskTreatmentFollowUp>, IBcmRiskTreatmentFollowUpRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskTreatmentFollowUpRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
