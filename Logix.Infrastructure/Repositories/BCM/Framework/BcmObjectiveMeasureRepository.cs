using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmObjectiveMeasureRepository : GenericRepository<BcmObjectiveMeasure>, IBcmObjectiveMeasureRepository //ObjectiveMeasure 
    {
        public BcmObjectiveMeasureRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
