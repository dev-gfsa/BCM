using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.WF;

namespace Logix.Infrastructure.Repositories
{
    public class WFRepositoryManager : IWFRepositoryManager
    {
        private readonly IWfApplicationRepository wfApplicationRepository;
        private readonly IWfDynamicAttributeRepository wfDynamicAttributeRepository;

        private readonly IWfAppGroupRepository wfAppGroupRepository;
        private readonly IWfAppTypeRepository wfAppTypeRepository;

        private readonly IWfAppTypeTableRepository wfAppTypeTableRepository;
        private readonly IWfLookUpCatagoryRepository wfLookUpCatagoryRepository;
        private readonly IWfStepsTransactionRepository wfStepsTransactionRepository;
        private readonly IWfStepRepository wfStepRepository;
        private readonly IWfApplicationsStatusRepository wfApplicationsStatusRepository;
        private readonly IWfDynamicValueRepository wfDynamicValueRepository;
        private readonly IWfStatusRepository wfStatusRepository;
        private readonly IWfStepsNotificationRepository wfStepsNotificationRepository;
        private readonly IUnitOfWork unitOfWork;

        public WFRepositoryManager(
            IWfApplicationRepository wfApplicationRepository,
            IWfDynamicAttributeRepository wfDynamicAttributeRepository,
            IWfAppGroupRepository wfAppGroupRepository,
            IWfAppTypeRepository wfAppTypeRepository,
            IWfAppTypeTableRepository wfAppTypeTableRepository,
            IWfLookUpCatagoryRepository wfLookUpCatagoryRepository,
            IWfStepsTransactionRepository wfStepsTransactionRepository,
            IWfStepRepository wfStepRepository,
            IWfApplicationsStatusRepository wfApplicationsStatusRepository,
            IWfDynamicValueRepository wfDynamicValueRepository,
             IWfStatusRepository wfStatusRepository,
             IWfStepsNotificationRepository wfStepsNotificationRepository,
            IUnitOfWork unitOfWork

            )
        {
            this.wfApplicationRepository = wfApplicationRepository;
            this.wfDynamicAttributeRepository = wfDynamicAttributeRepository;

            this.wfAppGroupRepository = wfAppGroupRepository;
            this.wfAppTypeRepository = wfAppTypeRepository;

            this.wfAppTypeTableRepository = wfAppTypeTableRepository;
            this.wfLookUpCatagoryRepository = wfLookUpCatagoryRepository;
            this.wfStepsTransactionRepository = wfStepsTransactionRepository;
            this.wfStepRepository = wfStepRepository;
            this.wfApplicationsStatusRepository = wfApplicationsStatusRepository;
            this.wfDynamicValueRepository = wfDynamicValueRepository;
            this.wfStatusRepository = wfStatusRepository;
            this.wfStepsNotificationRepository = wfStepsNotificationRepository;
            this.unitOfWork = unitOfWork;
        }

        public IWfApplicationRepository WfApplicationRepository => wfApplicationRepository;
        public IWfDynamicAttributeRepository WfDynamicAttributeRepository => wfDynamicAttributeRepository;

        public IWfAppGroupRepository WfAppGroupRepository => wfAppGroupRepository;
        public IWfAppTypeRepository WfAppTypeRepository => wfAppTypeRepository;

        public IWfAppTypeTableRepository WfAppTypeTableRepository => wfAppTypeTableRepository;
        public IWfLookUpCatagoryRepository WfLookUpCatagoryRepository => wfLookUpCatagoryRepository;

        public IUnitOfWork UnitOfWork => unitOfWork;

        public IWfStepsTransactionRepository WfStepsTransactionRepository => wfStepsTransactionRepository;

        public IWfStepRepository WfStepRepository => wfStepRepository;

        public IWfApplicationsStatusRepository WfApplicationsStatusRepository => wfApplicationsStatusRepository;

        public IWfDynamicValueRepository WfDynamicValueRepository => wfDynamicValueRepository;

        public IWfStatusRepository WfStatusRepository => wfStatusRepository;

        public IWfStepsNotificationRepository WfStepsNotificationRepository => wfStepsNotificationRepository;
    }
}
