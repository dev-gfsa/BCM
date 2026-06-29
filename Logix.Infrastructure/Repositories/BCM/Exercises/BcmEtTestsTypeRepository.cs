
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtTestsTypeRepository : GenericRepository<BcmEtTestsType>, IBcmEtTestsTypeRepository

    {
        public BcmEtTestsTypeRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



