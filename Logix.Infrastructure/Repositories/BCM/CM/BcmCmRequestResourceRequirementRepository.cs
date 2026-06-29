using Logix.Application.Interfaces.IRepositories.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BcmCmRequestResourceRequirementRepository : GenericRepository<BcmCmRequestResourceRequirement>, IBcmCmRequestResourceRequirementRepository
    {
        public BcmCmRequestResourceRequirementRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
