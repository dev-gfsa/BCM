

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpExternalStakeholdersCommDuringCrisesRepository : GenericRepository<BcmWcpExternalStakeholdersCommDuringCrises>,
       IBcmWcpExternalStakeholdersCommDuringCrisesRepository //BcmWcpExternalStakeholdersCommDuringCrises 
    {
        private readonly ApplicationDbContext context;
        public BcmWcpExternalStakeholdersCommDuringCrisesRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }


}
