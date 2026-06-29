using Logix.Application.Interfaces.IServices.WA;

namespace Logix.Application.Interfaces.IServices
{
    public interface IWaServiceManager
    {
        IWaWhatsappSettingService WaWhatsappSettingService { get; }
        IWaTemplateMessageService WaTemplateMessageService { get; }
        IWaTemplateMessageValueService WaTemplateMessageValueService { get; }
        IWaDirectMessageService WaDirectMessageService { get; }
        IWhatsappBusinessService WhatsappBusinessService { get; }
    }
}
