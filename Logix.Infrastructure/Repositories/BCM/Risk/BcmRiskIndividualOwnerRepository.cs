using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskIndividualOwnerRepository : GenericRepository<BcmRiskIndividualOwner>, IBcmRiskIndividualOwnerRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskIndividualOwnerRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
