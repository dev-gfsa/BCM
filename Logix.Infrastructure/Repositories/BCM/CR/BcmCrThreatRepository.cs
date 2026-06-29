using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrThreatRepository : GenericRepository<BcmCrThreat>, IBcmCrThreatRepository //BcmCrThreat 
    {
        private readonly ApplicationDbContext context;
        public BcmCrThreatRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCrThreatVw>> GetAllFromView(Expression<Func<BcmCrThreatVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCrThreatVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCrThreatVw>();
            }
        }
    }
}
