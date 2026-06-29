
using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrThreatsRiskAssessmentRepository : GenericRepository<BcmCrThreatsRiskAssessment>, IBcmCrThreatsRiskAssessmentRepository //BcmCrThreatsRiskAssessment 
    {
        private readonly ApplicationDbContext context;

        public BcmCrThreatsRiskAssessmentRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;


        }

        public async Task<IEnumerable<BcmCrThreatsRiskAssessmentVw>> GetAllFromView(Expression<Func<BcmCrThreatsRiskAssessmentVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCrThreatsRiskAssessmentVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCrThreatsRiskAssessmentVw>();
            }
        }
    }
}
