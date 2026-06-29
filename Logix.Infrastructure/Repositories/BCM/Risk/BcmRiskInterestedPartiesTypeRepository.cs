using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskInterestedPartiesTypeRepository : GenericRepository<BcmRiskInterestedPartiesType>, IBcmRiskInterestedPartiesTypeRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskInterestedPartiesTypeRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
