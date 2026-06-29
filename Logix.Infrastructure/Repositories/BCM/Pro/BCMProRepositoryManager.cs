using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.Pro;

namespace Logix.Infrastructure.Repositories.BCM.Pro
{
    public class BCMProRepositoryManager : IBCMProRepositoryManager //Pro
    {
        private readonly IBcmProActivityRepository bcmProActivityService;
        private readonly IBcmProActivityOwnerRepository bcmProActivityOwnerService;
        private readonly IBcmProActivityPersonsInvolveRepository bcmProActivityPersonsInvolveService;
        private readonly IUnitOfWork unitOfWork;


        public BCMProRepositoryManager(
            IBcmProActivityRepository bcmProActivityService,
            IBcmProActivityOwnerRepository bcmProActivityOwnerService,
            IBcmProActivityPersonsInvolveRepository bcmProActivityPersonsInvolveService,
            IUnitOfWork unitOfWork
            )
        {
            this.bcmProActivityService = bcmProActivityService;
            this.bcmProActivityOwnerService = bcmProActivityOwnerService;
            this.bcmProActivityPersonsInvolveService = bcmProActivityPersonsInvolveService;
            this.unitOfWork = unitOfWork;
        }

        public IBcmProActivityRepository BcmProActivityRepository => bcmProActivityService;
        public IBcmProActivityOwnerRepository BcmProActivityOwnerRepository => bcmProActivityOwnerService;
        public IBcmProActivityPersonsInvolveRepository BcmProActivityPersonsInvolveRepository => bcmProActivityPersonsInvolveService;
        public IUnitOfWork UnitOfWork => unitOfWork;

    }
}
