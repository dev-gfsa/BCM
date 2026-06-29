using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrPlanRecomendedFirstAidRepository : GenericRepository<BcmCrPlanRecomendedFirstAid>, IBcmCrPlanRecomendedFirstAidRepository //BcmCrPlanRecomendedFirstAid 
    {
        private readonly ApplicationDbContext context;
        public BcmCrPlanRecomendedFirstAidRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;

        }
        public async Task<IEnumerable<BcmCrPlanRecomendedFirstAidVw>> GetAllFromView(Expression<Func<BcmCrPlanRecomendedFirstAidVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCrPlanRecomendedFirstAidVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCrPlanRecomendedFirstAidVw>();
            }
        }
    }
}
