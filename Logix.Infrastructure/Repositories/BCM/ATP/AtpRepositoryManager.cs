using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.ATP;

namespace Logix.Infrastructure.Repositories.BCM.ATP
{
    public class AtpRepositoryManager : IAtpManagerRepository
    {
        private readonly IBcmAtpTypeoftrainingRepository bcmAtpTypeoftrainingRepository;
        private readonly IBcmAtpTrainingRepository bcmAtpTrainingRepository;
        private readonly IUnitOfWork unitOfWork;

        public AtpRepositoryManager(
             IBcmAtpTypeoftrainingRepository bcmAtpTypeoftrainingRepository,
             IBcmAtpTrainingRepository bcmAtpTrainingRepository,
             IUnitOfWork unitOfWork
            )
        {
            this.bcmAtpTypeoftrainingRepository = bcmAtpTypeoftrainingRepository;
            this.bcmAtpTrainingRepository = bcmAtpTrainingRepository;
            this.unitOfWork = unitOfWork;
        }
        public IBcmAtpTypeoftrainingRepository BcmAtpTypeoftrainingRepository => bcmAtpTypeoftrainingRepository;
        public IBcmAtpTrainingRepository BcmAtpTrainingRepository => bcmAtpTrainingRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;

    }
}
