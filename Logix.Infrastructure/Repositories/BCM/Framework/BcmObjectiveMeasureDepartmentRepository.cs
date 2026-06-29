using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmObjectiveMeasureDepartmentRepository : GenericRepository<BcmObjectiveMeasureDepartment>, IBcmObjectiveMeasureDepartmentRepository //ObjectiveMeasureDepartment 
    {
        public BcmObjectiveMeasureDepartmentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
