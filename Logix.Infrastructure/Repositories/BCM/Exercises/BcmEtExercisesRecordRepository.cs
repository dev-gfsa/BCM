
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtExercisesRecordRepository : GenericRepository<BcmEtExercisesRecord>, IBcmEtExercisesRecordRepository

    {
        public BcmEtExercisesRecordRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



