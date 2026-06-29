
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Excersise
{
    public class BcmEtTableTopTestMethodRepository : GenericRepository<BcmEtTableTopTestMethod>, IBcmEtTableTopTestMethodRepository

    {
        public BcmEtTableTopTestMethodRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



