

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpExternalStakeholdersCommAfterCrisesRepository : GenericRepository<BcmWcpExternalStakeholdersCommAfterCrises>,
       IBcmWcpExternalStakeholdersCommAfterCrisesRepository //BcmWcpExternalStakeholdersCommAfterCrises 
    {
        private readonly ApplicationDbContext context;
        public BcmWcpExternalStakeholdersCommAfterCrisesRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }


}
