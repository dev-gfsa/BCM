using Logix.Application.Interfaces.IRepositories.WA;
using Logix.Domain.WA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WA
{
    public class WaTemplateMessageRepository : GenericRepository<WaTemplateMessage>, IWaTemplateMessageRepository
    {
        public WaTemplateMessageRepository(ApplicationDbContext context) : base(context)
        {
        }


    }
}
