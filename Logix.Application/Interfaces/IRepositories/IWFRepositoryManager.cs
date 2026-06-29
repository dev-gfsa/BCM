using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.WF;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IWFRepositoryManager
    {
        IWfApplicationRepository WfApplicationRepository { get; }
        IWfDynamicAttributeRepository WfDynamicAttributeRepository { get; }

        IWfAppGroupRepository WfAppGroupRepository { get; }
        IWfAppTypeRepository WfAppTypeRepository { get; }

        IWfLookUpCatagoryRepository WfLookUpCatagoryRepository { get; }
        IWfAppTypeTableRepository WfAppTypeTableRepository { get; }
        IWfStepsTransactionRepository WfStepsTransactionRepository { get; }
        IWfStepRepository WfStepRepository { get; }
        IWfApplicationsStatusRepository WfApplicationsStatusRepository { get; }
        IWfDynamicValueRepository WfDynamicValueRepository { get; }
        IWfStatusRepository WfStatusRepository { get; }
        IWfStepsNotificationRepository WfStepsNotificationRepository { get; }
        IUnitOfWork UnitOfWork { get; }

    }



}
