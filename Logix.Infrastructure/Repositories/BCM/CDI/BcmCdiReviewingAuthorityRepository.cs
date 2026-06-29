using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CDI;
using Logix.Domain.BCM.CDI;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CDI
{
    public class BcmCdiReviewingAuthorityRepository : GenericRepository<BcmCdiReviewingAuthority>, IBcmCdiReviewingAuthorityRepository //BcmCdiReviewingAuthority 
    {
        private readonly ApplicationDbContext context;
        public BcmCdiReviewingAuthorityRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCdiReviewingAuthorityVw>> GetAllFromView(Expression<Func<BcmCdiReviewingAuthorityVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCdiReviewingAuthorityVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCdiReviewingAuthorityVw>();
            }
        }
    }
}
