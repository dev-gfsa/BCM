using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpReviewerRepository : GenericRepository<BcmItdrpReviewer>, IBcmItdrpReviewerRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpReviewerRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
