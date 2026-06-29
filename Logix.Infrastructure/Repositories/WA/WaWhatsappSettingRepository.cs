using Logix.Application.Interfaces.IRepositories.WA;
using Logix.Domain.WA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WA
{
    public class WaWhatsappSettingRepository : GenericRepository<WaWhatsappSetting>, IWaWhatsappSettingRepository
    {
        public WaWhatsappSettingRepository(ApplicationDbContext context) : base(context)
        {
        }


    }
}
