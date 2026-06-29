
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtExercisesReportRepository : GenericRepository<BcmEtExercisesReport>, IBcmEtExercisesReportRepository

    {
        public BcmEtExercisesReportRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



