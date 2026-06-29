using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmRecoveryProcedureMatrixRepository : GenericRepository<BcmRecoveryProcedureMatrix>, IBcmRecoveryProcedureMatrixRepository //RecoveryProcedureMatrix 
    {
        public BcmRecoveryProcedureMatrixRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
