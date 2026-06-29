using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtTableTopMethodReviewCommentRepository : GenericRepository<BcmEtTableTopMethodReviewComment>, IBcmEtTableTopMethodReviewCommentRepository
    {
        public BcmEtTableTopMethodReviewCommentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
