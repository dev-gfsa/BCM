

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpRelatedDocuementRepository : GenericRepository<BcmWcpRelatedDocuement>,
       IBcmWcpRelatedDocuementRepository //BcmWcpRelatedDocuement 
    {
        private readonly ApplicationDbContext context;
        public BcmWcpRelatedDocuementRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }


}
