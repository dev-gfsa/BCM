using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.WF;
using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfDynamicAttributeRepository : GenericRepository<WfDynamicAttribute>, IWfDynamicAttributeRepository
    {
        private readonly ApplicationDbContext context;

        public WfDynamicAttributeRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<WfDynamicAttributesVw>> GetAllView(Expression<Func<WfDynamicAttributesVw, bool>> expression)
        {
            try
            {
                return await context.Set<WfDynamicAttributesVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<WfDynamicAttributesVw>();
            }
        }

    }
}
