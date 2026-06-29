using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpApproverRepository : GenericRepository<BcmItdrpApprover>, IBcmItdrpApproverRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpApproverRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
