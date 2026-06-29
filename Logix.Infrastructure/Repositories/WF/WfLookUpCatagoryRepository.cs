using Logix.Application.Interfaces.IRepositories.WF;
using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfLookUpCatagoryRepository : GenericRepository<WfLookUpCatagory>, IWfLookUpCatagoryRepository
    {
        public WfLookUpCatagoryRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
