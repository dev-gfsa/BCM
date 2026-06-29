using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmRecoveryProcedureMatrixDetailRepository : GenericRepository<BcmRecoveryProcedureMatrixDetail>, IBcmRecoveryProcedureMatrixDetailRepository //RecoveryProcedureMatrixDetail 
    {
        public BcmRecoveryProcedureMatrixDetailRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
