using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.WA;

namespace Logix.Application.Services
{
    public class WaServiceManager : IWaServiceManager
    {
        private readonly IWaWhatsappSettingService waWhatsappSettingService;
        private readonly IWaTemplateMessageValueService waTemplateMessageValueService;
        private readonly IWaTemplateMessageService waTemplateMessageService;
        private readonly IWaDirectMessageService waDirectMessageService;
        private readonly IWhatsappBusinessService whatsappBusinessService;

        public WaServiceManager(
             IWaWhatsappSettingService waWhatsappSettingService,
             IWaTemplateMessageValueService waTemplateMessageValueService,
             IWaTemplateMessageService waTemplateMessageService,
             IWaDirectMessageService waDirectMessageService,
             IWhatsappBusinessService whatsappBusinessService
            )
        {

            this.waWhatsappSettingService = waWhatsappSettingService;
            this.waTemplateMessageValueService = waTemplateMessageValueService;
            this.waTemplateMessageService = waTemplateMessageService;
            this.waDirectMessageService = waDirectMessageService;
            this.whatsappBusinessService = whatsappBusinessService;
        }

        public IWaWhatsappSettingService WaWhatsappSettingService => waWhatsappSettingService;
        public IWaTemplateMessageValueService WaTemplateMessageValueService => waTemplateMessageValueService;
        public IWaTemplateMessageService WaTemplateMessageService => waTemplateMessageService;
        public IWaDirectMessageService WaDirectMessageService => waDirectMessageService;
        public IWhatsappBusinessService WhatsappBusinessService => whatsappBusinessService;
    }
}
