using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.WA;

namespace Logix.Infrastructure.Repositories
{
    public class WaRepositoryManager : IWaRepositoryManager
    {
        private readonly IWaWhatsappSettingRepository waWhatsappSettingRepository;
        private readonly IWaTemplateMessageValueRepository waTemplateMessageValueRepository;
        private readonly IWaTemplateMessageRepository waTemplateMessageRepository;
        private readonly IWaDirectMessageRepository waDirectMessageRepository;
        private readonly IWhatsappBusinessRepository whatsappBusinessRepository;
        private readonly IUnitOfWork unitOfWork;

        public WaRepositoryManager(
            IWaWhatsappSettingRepository waWhatsappSettingRepository,
            IWaTemplateMessageValueRepository waTemplateMessageValueRepository,
            IWaTemplateMessageRepository waTemplateMessageRepository,
            IWaDirectMessageRepository waDirectMessageRepository,
            IWhatsappBusinessRepository whatsappBusinessRepository,
            IUnitOfWork unitOfWork
            )
        {

            this.waWhatsappSettingRepository = waWhatsappSettingRepository;
            this.waTemplateMessageValueRepository = waTemplateMessageValueRepository;
            this.waTemplateMessageRepository = waTemplateMessageRepository;
            this.waDirectMessageRepository = waDirectMessageRepository;
            this.whatsappBusinessRepository = whatsappBusinessRepository;
            this.unitOfWork = unitOfWork;
        }

        public IWaWhatsappSettingRepository WaWhatsappSettingRepository => waWhatsappSettingRepository;
        public IWaTemplateMessageValueRepository WaTemplateMessageValueRepository => waTemplateMessageValueRepository;
        public IWaTemplateMessageRepository WaTemplateMessageRepository => waTemplateMessageRepository;
        public IWaDirectMessageRepository WaDirectMessageRepository => waDirectMessageRepository;
        public IWhatsappBusinessRepository WhatsappBusinessRepository => whatsappBusinessRepository;

        public IUnitOfWork UnitOfWork => unitOfWork;
    }
}
