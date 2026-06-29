
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtParticipanetsVendorRepository : GenericRepository<BcmEtParticipanetsVendor>, IBcmEtParticipanetsVendorRepository

    {
        public BcmEtParticipanetsVendorRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



