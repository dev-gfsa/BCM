using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrCrisesResponseTeamRepository : GenericRepository<BcmCrCrisesResponseTeam>, IBcmCrCrisesResponseTeamRepository //BcmCrCrisesResponseTeam 
    {
        private readonly ApplicationDbContext context;
        public BcmCrCrisesResponseTeamRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCrCrisesResponseTeamVw>> GetAllFromView(Expression<Func<BcmCrCrisesResponseTeamVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCrCrisesResponseTeamVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCrCrisesResponseTeamVw>();
            }
        }
    }
}
