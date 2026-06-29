using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmTeamContactRepository : GenericRepository<BcmTeamContact>, IBcmTeamContactRepository //BcmTeamContact 
    {
        private readonly ApplicationDbContext context;
        public BcmTeamContactRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;

        }
        public async Task<IEnumerable<BcmTeamContactVw>> GetAllFromView(Expression<Func<BcmTeamContactVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmTeamContactVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmTeamContactVw>();
            }
        }
    }
}
