using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskInterestedPartyRepository : GenericRepository<BcmRiskInterestedParty>, IBcmRiskInterestedPartyRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskInterestedPartyRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
