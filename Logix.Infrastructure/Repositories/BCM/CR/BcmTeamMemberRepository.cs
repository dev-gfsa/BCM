using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmTeamMemberRepository : GenericRepository<BcmTeamMember>, IBcmTeamMemberRepository //BcmTeamMember 
    {
        private readonly ApplicationDbContext context;
        public BcmTeamMemberRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmTeamMemberVw>> GetAllFromView(Expression<Func<BcmTeamMemberVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmTeamMemberVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmTeamMemberVw>();
            }
        }
    }
}
