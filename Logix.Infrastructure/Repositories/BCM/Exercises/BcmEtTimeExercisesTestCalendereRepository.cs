
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtTimeExercisesTestCalendereRepository : GenericRepository<BcmEtTimeExercisesTestCalender>, IBcmEtTimeExercisesTestCalenderRepository

    {
        public BcmEtTimeExercisesTestCalendereRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



