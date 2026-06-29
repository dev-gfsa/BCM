
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtRelatedBcpRepository : GenericRepository<BcmEtRelatedBcp>, IBcmEtRelatedBcpRepository

    {
        public BcmEtRelatedBcpRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



