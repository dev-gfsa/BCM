
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtCheckListItemRepository : GenericRepository<BcmEtCheckListItem>, IBcmEtCheckListItemRepository

    {
        public BcmEtCheckListItemRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



