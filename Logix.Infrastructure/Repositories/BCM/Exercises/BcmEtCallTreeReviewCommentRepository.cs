
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtCallTreeReviewCommentRepository : GenericRepository<BcmEtCallTreeReviewComment>, IBcmEtCallTreeReviewCommentRepository

    {
        public BcmEtCallTreeReviewCommentRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



