using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.WF;
using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfApplicationRepository : GenericRepository<WfApplication>, IWfApplicationRepository
    {
        private readonly ApplicationDbContext context;

        public WfApplicationRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;

        }
        public async Task<IEnumerable<WfApplicationsVw>> GetAllView(Expression<Func<WfApplicationsVw, bool>> expression)
        {
            try
            {
                return await context.Set<WfApplicationsVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<WfApplicationsVw>();
            }
        }

    }
}
