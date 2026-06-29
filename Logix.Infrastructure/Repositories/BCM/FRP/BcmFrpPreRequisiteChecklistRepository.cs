

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpPreRequisiteChecklistRepository : GenericRepository<BcmFrpPreRequisiteChecklist>,
       IBcmFrpPreRequisiteChecklistRepository //BcmFrpPreRequisiteChecklist 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpPreRequisiteChecklistRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }
}
