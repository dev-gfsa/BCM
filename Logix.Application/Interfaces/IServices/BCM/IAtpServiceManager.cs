using Logix.Application.Interfaces.IServices.BCM.ATP;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IAtpServiceManager
    {
        IBcmAtpTypeoftrainingService BcmAtpTypeoftrainingService { get; }
        IBcmAtpTrainingService BcmAtpTrainingService { get; }
    }
}
