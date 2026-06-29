using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpItlocationRepository : GenericRepository<BcmItdrpItlocation>, IBcmItdrpItlocationRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpItlocationRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
