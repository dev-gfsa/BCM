using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrPlanAdditionDocSourceRepository : GenericRepository<BcmCrPlanAdditionDocSource>, IBcmCrPlanAdditionDocSourceRepository //BcmCrPlanAdditionDocSource 
    {
        private readonly ApplicationDbContext context;
        public BcmCrPlanAdditionDocSourceRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCrPlanAdditionDocSourcesVw>> GetAllFromView(Expression<Func<BcmCrPlanAdditionDocSourcesVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCrPlanAdditionDocSourcesVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCrPlanAdditionDocSourcesVw>();
            }
        }
    }
}
