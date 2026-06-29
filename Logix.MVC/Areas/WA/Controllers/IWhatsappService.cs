using Logix.MVC.Areas.WA.Models;

namespace Logix.MVC.Areas.WA.Controllers
{
    public interface IWhatsappService
    {
        //public Task<dynamic> SendWhatsAppTextMessage(WhatsappTemplateClassVM sendTextMessageViewModel);

        //public Task<dynamic> ImageMessageByUrl(SendTextMessageViewModel obj);
        //public  Task<dynamic> DocumentMessageByUrl(WhatsappTemplateClassVM obj);
        public Task<dynamic> sendWhatsAppMessage(WhatsappTemplateClassVM obj);
    }

}
