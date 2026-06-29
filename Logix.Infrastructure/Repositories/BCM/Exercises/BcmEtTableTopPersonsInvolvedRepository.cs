
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtTableTopPersonsInvolvedRepository : GenericRepository<BcmEtTableTopPersonsInvolved>, IBcmEtTableTopPersonsInvolvedRepository

    {
        public BcmEtTableTopPersonsInvolvedRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



