
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtLessonsLearnedRepository : GenericRepository<BcmEtLessonsLearned>, IBcmEtLessonsLearnedRepository

    {
        public BcmEtLessonsLearnedRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



