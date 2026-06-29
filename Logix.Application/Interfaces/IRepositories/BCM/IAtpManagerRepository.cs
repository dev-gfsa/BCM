using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.ATP;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IAtpManagerRepository
    {
        IBcmAtpTypeoftrainingRepository BcmAtpTypeoftrainingRepository { get; }
        IUnitOfWork UnitOfWork { get; }
        IBcmAtpTrainingRepository BcmAtpTrainingRepository { get; }
    }
}
