using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrResponseMeasureRepository : GenericRepository<BcmCrResponseMeasure>, IBcmCrResponseMeasureRepository //BcmCrResponseMeasure 
    {
        private readonly ApplicationDbContext context;
        public BcmCrResponseMeasureRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCrResponseMeasuresVw>> GetAllFromView(Expression<Func<BcmCrResponseMeasuresVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCrResponseMeasuresVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCrResponseMeasuresVw>();
            }
        }
    }
}
