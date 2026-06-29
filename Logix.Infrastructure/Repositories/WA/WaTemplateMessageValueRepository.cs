using Logix.Application.Interfaces.IRepositories.WA;
using Logix.Domain.WA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WA
{
    public class WaTemplateMessageValueRepository : GenericRepository<WaTemplateMessageValue>, IWaTemplateMessageValueRepository
    {
        public WaTemplateMessageValueRepository(ApplicationDbContext context) : base(context)
        {
        }


    }
}
