using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.WF;

namespace Logix.Application.Services
{
    public class WFServiceManager : IWFServiceManager
    {
        private readonly IWfApplicationService wfApplicationService;
        private readonly IWfDynamicAttributeService wfDynamicAttributeService;

        private readonly IWfAppGroupService wfAppGroupService;
        private readonly IWfAppTypeService wfAppTypeService;

        private readonly IWfLookUpCatagoryService wfLookUpCatagoryService;
        private readonly IWfAppTypeTableService wfAppTypeTableService;
        private readonly IWfStepsTransactionService wfStepsTransactionService;
        private readonly IWfStepService wfStepService;
        private readonly IWfApplicationsStatusService wfApplicationsStatusService;

        private readonly IWfStepsNotificationService wfStepsNotificationService;

        public WFServiceManager(
             IWfApplicationService wfApplicationService,
             IWfDynamicAttributeService wfDynamicAttributeService,
             IWfAppGroupService wfAppGroupService,
             IWfAppTypeService wfAppTypeService,
             IWfLookUpCatagoryService wfLookUpCatagoryService,
             IWfAppTypeTableService wfAppTypeTableService,
             IWfStepsTransactionService wfStepsTransactionService,
             IWfStepService wfStepService,
             IWfApplicationsStatusService wfApplicationsStatusService,

             IWfStepsNotificationService wfStepsNotificationService
            )
        {
            this.wfApplicationService = wfApplicationService;
            this.wfDynamicAttributeService = wfDynamicAttributeService;

            this.wfAppGroupService = wfAppGroupService;
            this.wfAppTypeService = wfAppTypeService;

            this.wfLookUpCatagoryService = wfLookUpCatagoryService;
            this.wfAppTypeTableService = wfAppTypeTableService;
            this.wfStepsTransactionService = wfStepsTransactionService;
            this.wfStepService = wfStepService;
            this.wfApplicationsStatusService = wfApplicationsStatusService;

            this.wfStepsNotificationService = wfStepsNotificationService;
        }

        public IWfApplicationService WfApplicationService => wfApplicationService;
        public IWfDynamicAttributeService WfDynamicAttributeService => wfDynamicAttributeService;

        public IWfAppGroupService WfAppGroupService => wfAppGroupService;
        public IWfAppTypeService WfAppTypeService => wfAppTypeService;

        public IWfLookUpCatagoryService WfLookUpCatagoryService => wfLookUpCatagoryService;
        public IWfAppTypeTableService WfAppTypeTableService => wfAppTypeTableService;

        public IWfStepsTransactionService WfStepsTransactionService => WfStepsTransactionService;

        public IWfStepService WfStepService => wfStepService;



        public IWfStepsNotificationService IWfStepsNotificationService => wfStepsNotificationService;

        IWfApplicationsStatusService IWFServiceManager.WfApplicationsStatusService => wfApplicationsStatusService;
    }
}
