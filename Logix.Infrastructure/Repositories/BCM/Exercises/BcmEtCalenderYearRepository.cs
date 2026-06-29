
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtCalenderYearRepository : GenericRepository<BcmEtCalenderYear>, IBcmEtCalenderYearRepository

    {
        public BcmEtCalenderYearRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



