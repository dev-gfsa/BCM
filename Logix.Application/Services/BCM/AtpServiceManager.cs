using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.ATP;

namespace Logix.Application.Services.BCM
{
    public class AtpServiceManager : IAtpServiceManager
    {
        private readonly IBcmAtpTypeoftrainingService bcmAtpTypeoftrainingService;
        private readonly IBcmAtpTrainingService bcmAtpTrainingService;

        public AtpServiceManager(
           IBcmAtpTypeoftrainingService bcmAtpTypeoftrainingService,
           IBcmAtpTrainingService bcmAtpTrainingService


         )
        {
            this.bcmAtpTypeoftrainingService = bcmAtpTypeoftrainingService;
            this.bcmAtpTrainingService = bcmAtpTrainingService;


        }
        public IBcmAtpTypeoftrainingService BcmAtpTypeoftrainingService => bcmAtpTypeoftrainingService;
        public IBcmAtpTrainingService BcmAtpTrainingService => bcmAtpTrainingService;

    }
}
