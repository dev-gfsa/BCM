
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Excersise
{
    public class BcmEtTableTopMethodVerificationRepository : GenericRepository<BcmEtTableTopMethodVerification>, IBcmEtTableTopMethodVerificationRepository

    {
        public BcmEtTableTopMethodVerificationRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



