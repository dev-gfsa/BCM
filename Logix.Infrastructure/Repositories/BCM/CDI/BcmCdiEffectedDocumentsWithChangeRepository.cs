using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CDI;
using Logix.Domain.BCM.CDI;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CDI
{
    public class BcmCdiEffectedDocumentsWithChangeRepository : GenericRepository<BcmCdiEffectedDocumentsWithChange>, IBcmCdiEffectedDocumentsWithChangeRepository //BcmCdiEffectedDocumentsWithChange 
    {
        private readonly ApplicationDbContext context;
        public BcmCdiEffectedDocumentsWithChangeRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCdiEffectedDocumentsWithChangeVw>> GetAllFromView(Expression<Func<BcmCdiEffectedDocumentsWithChangeVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCdiEffectedDocumentsWithChangeVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCdiEffectedDocumentsWithChangeVw>();
            }
        }
    }
}
