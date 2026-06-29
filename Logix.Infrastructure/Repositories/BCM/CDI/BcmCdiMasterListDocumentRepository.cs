using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CDI;
using Logix.Domain.BCM.CDI;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CDI
{
    public class BcmCdiMasterListDocumentRepository : GenericRepository<BcmCdiMasterListDocument>, IBcmCdiMasterListDocumentRepository //BcmCdiMasterListDocument 
    {
        private readonly ApplicationDbContext context;
        public BcmCdiMasterListDocumentRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCdiMasterListDocumentsVw>> GetAllFromView(Expression<Func<BcmCdiMasterListDocumentsVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCdiMasterListDocumentsVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCdiMasterListDocumentsVw>();
            }
        }
    }
}
