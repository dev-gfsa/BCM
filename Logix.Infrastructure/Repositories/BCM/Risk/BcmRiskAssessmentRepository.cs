using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskAssessmentRepository : GenericRepository<BcmRiskAssessment>, IBcmRiskAssessmentRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskAssessmentRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public Task<bool> UpdateStatus(long id, string status)
        {
            throw new NotImplementedException();
        }
    }
}
