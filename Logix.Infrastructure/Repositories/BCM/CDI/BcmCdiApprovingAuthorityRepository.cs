using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CDI;
using Logix.Domain.BCM.CDI;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCdiApprovingAuthorityRepository : GenericRepository<BcmCdiApprovingAuthority>, IBcmCdiApprovingAuthorityRepository //BcmCdiApprovingAuthority 
    {
        private readonly ApplicationDbContext context;
        public BcmCdiApprovingAuthorityRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCdiApprovingAuthorityVw>> GetAllFromView(Expression<Func<BcmCdiApprovingAuthorityVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCdiApprovingAuthorityVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCdiApprovingAuthorityVw>();
            }
        }
    }
}
