using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class InvestEmployeeRepository : GenericRepository<InvestEmployee>, IInvestEmployeeRepository
    {
        public InvestEmployeeRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
