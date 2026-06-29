using System.Linq.Expressions;
using System.Text.RegularExpressions;
using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaImpactRepository : GenericRepository<BcmBiaImpact>, IBcmBiaImpactRepository //BiaImpact 
    {
        private ApplicationDbContext _context;
        public BcmBiaImpactRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<BcmBiaImpact?> GetOneImpact(Expression<Func<BcmBiaImpact, bool>> expression)
        {
            return await _context.Set<BcmBiaImpact>().Where(expression).AsNoTracking().FirstOrDefaultAsync();
        }
    }
}
