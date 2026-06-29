using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IRepositories.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BcmCmApprovalSateRepository : GenericRepository<BcmCmApprovalSate>, IBcmCmApprovalSateRepository
    {
        private readonly ApplicationDbContext _context;
        public BcmCmApprovalSateRepository(ApplicationDbContext context) : base(context)
        {
            this._context = context;

        }

        public async Task<IEnumerable<BcmCmApprovalSateRepo>> BCM_CM_ApprovalSateReport()
        {
            try
            {
                var approvalStates = await _context.BcmCmApprovalSates
                    .AsNoTracking()
                    .Where(x => !x.IsDeleted)
                    .ToListAsync();

                var changeRequests = await _context.BcmCmChangeRequestImpactAnalysis
                    .AsNoTracking().Where(x => x.IsDeleted == false)
                    .ToListAsync();

                var result = approvalStates
                    .GroupJoin(
                        changeRequests,
                        s => s.Id,
                        a => a.ApprovalState,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new BcmCmApprovalSateRepo()
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,
                        Color = t.s.Color,
                        count = t.numberrequest.Count()
                    })
                    .OrderByDescending(r => r.count)
                    //.Select(f => new BcmCmApprovalSateRepo()
                    //{
                    //    Id = f.Id,
                    //    Name = f.Name,
                    //    Color = f.Color,
                    //    count = f.count,
                    //})
                    .ToList();
                return result;

            }
            catch (Exception ex)
            {
                throw new NotImplementedException();
            }


        }
    }
}
