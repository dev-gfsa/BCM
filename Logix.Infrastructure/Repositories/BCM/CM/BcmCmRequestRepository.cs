using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IRepositories.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BcmCmRequestRepository : GenericRepository<BcmCmRequest>, IBcmCmRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public BcmCmRequestRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

       
        public async Task<IEnumerable<BcmCmApprovalVw>> GetApproval(long requestId)
        {
            var result = await _context.BcmCmApprovalVw
                .Where(x => x.RequestId == requestId)
                .AsNoTracking()
                .ToListAsync();

            return result;
        }
    }
}