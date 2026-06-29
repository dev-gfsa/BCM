
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtCheckListExerciseReviewCommentRepository : GenericRepository<BcmEtCheckListExerciseReviewComment>, IBcmEtCheckListExerciseReviewCommentRepository

    {
        public BcmEtCheckListExerciseReviewCommentRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



