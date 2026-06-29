using Logix.Application.Interfaces.IServices.WF;

namespace Logix.Application.Interfaces.IServices
{
    public interface IWFServiceManager
    {
        IWfApplicationService WfApplicationService { get; }
        IWfDynamicAttributeService WfDynamicAttributeService { get; }

        IWfAppGroupService WfAppGroupService { get; }
        IWfAppTypeService WfAppTypeService { get; }

        IWfLookUpCatagoryService WfLookUpCatagoryService { get; }
        IWfAppTypeTableService WfAppTypeTableService { get; }
        IWfStepsTransactionService WfStepsTransactionService { get; }
        IWfApplicationsStatusService WfApplicationsStatusService { get; }

        IWfStepService WfStepService { get; }

        IWfStepsNotificationService IWfStepsNotificationService { get; }
    }
}
