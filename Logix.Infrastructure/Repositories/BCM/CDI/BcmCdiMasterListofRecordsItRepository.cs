using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CDI;
using Logix.Domain.BCM.CDI;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CDI
{
    public class BcmCdiMasterListofRecordsItRepository : GenericRepository<BcmCdiMasterListofRecordsIt>, IBcmCdiMasterListofRecordsItRepository //BcmCdiMasterListofRecordsIt 
    {
        private readonly ApplicationDbContext context;
        public BcmCdiMasterListofRecordsItRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
        public async Task<IEnumerable<BcmCdiMasterListofRecordsItVw>> GetAllFromView(Expression<Func<BcmCdiMasterListofRecordsItVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCdiMasterListofRecordsItVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCdiMasterListofRecordsItVw>();
            }
        }
    }
}
