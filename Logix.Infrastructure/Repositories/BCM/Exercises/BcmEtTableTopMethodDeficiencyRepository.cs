
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Excersise
{
    public class BcmEtTableTopMethodDeficiencyRepository : GenericRepository<BcmEtTableTopMethodDeficiency>, IBcmEtTableTopMethodDeficiencyRepository

    {
        public BcmEtTableTopMethodDeficiencyRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



