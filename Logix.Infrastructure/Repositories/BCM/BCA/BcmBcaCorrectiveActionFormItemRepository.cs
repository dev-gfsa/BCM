using Logix.Application.Interfaces.IRepositories.BCA;
using Logix.Domain.BCM.BCA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.IMP
{
    public class BcmBcaCorrectiveActionFormItemRepository : GenericRepository<BcmBcaCorrectiveActionFormItem>, IBcmBcaCorrectiveActionFormItemRepository
    {
        private readonly ApplicationDbContext context;

        public BcmBcaCorrectiveActionFormItemRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
