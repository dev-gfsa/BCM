using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskTreatmentRepository : GenericRepository<BcmRiskTreatment>, IBcmRiskTreatmentRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskTreatmentRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
