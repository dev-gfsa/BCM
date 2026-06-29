using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskTreatmentStatusRepository : GenericRepository<BcmRiskTreatmentStatus>, IBcmRiskTreatmentStatusRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskTreatmentStatusRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
