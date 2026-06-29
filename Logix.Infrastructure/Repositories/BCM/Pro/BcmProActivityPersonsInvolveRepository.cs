using Logix.Application.Interfaces.IRepositories.BCM.Pro;
using Logix.Domain.BCM.Pro;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Pro
{
    public class BcmProActivityPersonsInvolveRepository : GenericRepository<BcmProActivityPersonsInvolve>, IBcmProActivityPersonsInvolveRepository //ProActivityPersonsInvolve 
    {
        public BcmProActivityPersonsInvolveRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
