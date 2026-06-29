using Logix.Application.DTOs.WA;
using Logix.Domain.WA;

namespace Logix.MVC.Areas.WA.Models
{
    public class SendTextMessageViewModel
    {
        public string RecipientPhoneNumber { get; set; }
        public string Message { get; set; }
        public string Template { get; set; }
        public string Url { get; set; }


        public List<string> ListText { get; set; }

    }   
    
    public class SendDocumentTextViewModel
    {
        public string RecipientPhoneNumber { get; set; }
 
        public string TemplateMessage { get; set; }
        public string Url { get; set; }
        public string Filename { get; set; }


        public List<string> ListText { get; set; }

    }  
    public class WhatsappTemplateClassVM
    {
        //يستخدم ك قالب   لي ارسال اي رساله
        public string RecipientPhoneNumber { get; set; }


       public WaTemplateMessageValueDto WaTemplateMessageValue { get; set; }
       public object? DataMessage { get; set; }
        public bool HasDocument { get; set; }=false;
        public string DocumentUrl { get; set; }


    }
}
