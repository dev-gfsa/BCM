using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.Pro;

namespace Logix.Application.Services.BCM
{
    public class BCMProServiceManager : IBCMProServiceManager //Pro
    {
        private readonly IBcmProActivityService bcmProActivityService;
        private readonly IBcmProActivityOwnerService bcmProActivityOwnerService;
        private readonly IBcmProActivityPersonsInvolveService bcmProActivityPersonsInvolveService;

        public BCMProServiceManager(
            IBcmProActivityService bcmProActivityService,
            IBcmProActivityOwnerService bcmProActivityOwnerService,
            IBcmProActivityPersonsInvolveService bcmProActivityPersonsInvolveService
            )
        {
            this.bcmProActivityService = bcmProActivityService;
            this.bcmProActivityOwnerService = bcmProActivityOwnerService;
            this.bcmProActivityPersonsInvolveService = bcmProActivityPersonsInvolveService;
        }
        public IBcmProActivityService BcmProActivityService => bcmProActivityService;
        public IBcmProActivityOwnerService BcmProActivityOwnerService => bcmProActivityOwnerService;
        public IBcmProActivityPersonsInvolveService BcmProActivityPersonsInvolveService => bcmProActivityPersonsInvolveService;
    }
}
