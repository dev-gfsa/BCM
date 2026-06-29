using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysExchangeRateRepository : GenericRepository<SysExchangeRate>, ISysExchangeRateRepository
    {
        private readonly ApplicationDbContext context;

        public SysExchangeRateRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<SysExchangeRateListVW>> GetAllVW()
        {
            return await context.SysExchangeRateListsVws.ToListAsync();
        }
    }
}
