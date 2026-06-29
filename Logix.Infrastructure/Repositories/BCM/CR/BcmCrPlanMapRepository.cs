using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrPlanMapRepository : GenericRepository<BcmCrPlanMap>, IBcmCrPlanMapRepository //BcmCrPlanMap 
    {
        private readonly ApplicationDbContext context;
        public BcmCrPlanMapRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCrPlanMapsVw>> GetAllFromView(Expression<Func<BcmCrPlanMapsVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCrPlanMapsVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCrPlanMapsVw>();
            }
        }
    }
}
