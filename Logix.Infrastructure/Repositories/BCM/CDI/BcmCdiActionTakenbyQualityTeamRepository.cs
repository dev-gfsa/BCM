using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CDI;
using Logix.Domain.BCM.CDI;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CDI
{
    public class BcmCdiActionTakenbyQualityTeamRepository : GenericRepository<BcmCdiActionTakenbyQualityTeam>, IBcmCdiActionTakenbyQualityTeamRepository //BcmCdiActionTakenbyQualityTeam 
    {
        private readonly ApplicationDbContext context;
        public BcmCdiActionTakenbyQualityTeamRepository(ApplicationDbContext context) : base(context)
        {




            this.context = context;
        }
        public async Task<IEnumerable<BcmCdiActionTakenbyQualityTeamVw>> GetAllFromView(Expression<Func<BcmCdiActionTakenbyQualityTeamVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCdiActionTakenbyQualityTeamVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCdiActionTakenbyQualityTeamVw>();
            }
        }
    }
}
