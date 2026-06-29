

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpSocialMediaCommunicationDuringCrisesRepository : GenericRepository<BcmWcpSocialMediaCommunicationDuringCrises>,
       IBcmWcpSocialMediaCommunicationDuringCrisesRepository //BcmWcpSocialMediaCommunicationDuringCrises 
    {

        public BcmWcpSocialMediaCommunicationDuringCrisesRepository(ApplicationDbContext context) : base(context)
        {


        }

    }


}
