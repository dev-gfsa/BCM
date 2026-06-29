using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskTreatmentSupportingDocRepository : GenericRepository<BcmRiskTreatmentSupportingDoc>, IBcmRiskTreatmentSupportingDocRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskTreatmentSupportingDocRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
