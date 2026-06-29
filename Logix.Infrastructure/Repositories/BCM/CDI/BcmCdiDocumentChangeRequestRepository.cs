using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CDI;
using Logix.Domain.BCM.CDI;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CDI
{
    public class BcmCdiDocumentChangeRequestRepository : GenericRepository<BcmCdiDocumentChangeRequest>, IBcmCdiDocumentChangeRequestRepository //BcmCdiDocumentChangeRequest 
    {
        private readonly ApplicationDbContext context;
        public BcmCdiDocumentChangeRequestRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCdiDocumentChangeRequestVw>> GetAllFromView(Expression<Func<BcmCdiDocumentChangeRequestVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCdiDocumentChangeRequestVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCdiDocumentChangeRequestVw>();
            }
        }
    }
}
