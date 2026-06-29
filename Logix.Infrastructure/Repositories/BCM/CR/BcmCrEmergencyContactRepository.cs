using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrEmergencyContactRepository : GenericRepository<BcmCrEmergencyContact>, IBcmCrEmergencyContactRepository //BcmCrEmergencyContact 
    {
        private readonly ApplicationDbContext context;
        public BcmCrEmergencyContactRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;

        }
        public async Task<IEnumerable<BcmCrEmergencyContactVw>> GetAllFromView(Expression<Func<BcmCrEmergencyContactVw, bool>> expression)
        {
            try
            {
                return await context.Set<BcmCrEmergencyContactVw>().Where(expression).AsNoTracking().ToListAsync();

            }
            catch (Exception)
            {
                return new List<BcmCrEmergencyContactVw>();
            }
        }
    }
}
