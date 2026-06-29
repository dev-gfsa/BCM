using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.Pro;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMProRepositoryManager //Pro
    {
        IBcmProActivityRepository BcmProActivityRepository { get; }
        IBcmProActivityOwnerRepository BcmProActivityOwnerRepository { get; }
        IBcmProActivityPersonsInvolveRepository BcmProActivityPersonsInvolveRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }
}
