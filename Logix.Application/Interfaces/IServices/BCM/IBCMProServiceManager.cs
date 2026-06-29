using Logix.Application.Interfaces.IServices.BCM.Pro;


namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMProServiceManager //Pro
    {
        IBcmProActivityService BcmProActivityService { get; }
        IBcmProActivityOwnerService BcmProActivityOwnerService { get; }
        IBcmProActivityPersonsInvolveService BcmProActivityPersonsInvolveService { get; }

    }
}
