
using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrThreatsPlanRepository : GenericRepository<BcmCrThreatsPlan>, IBcmCrThreatsPlanRepository //BcmCrThreatsPlan 
    {
        private readonly ApplicationDbContext context;

        public BcmCrThreatsPlanRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;


        }

        public async Task<IEnumerable<BcmCrThreatsPlansVw>> GetAllFromView(Expression<Func<BcmCrThreatsPlansVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCrThreatsPlansVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCrThreatsPlansVw>();
            }
        }
    }
}
