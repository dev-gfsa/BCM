using Logix.Domain.WA;
using Logix.MVC.Areas.WA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Reflection;
using WhatsappBusiness.CloudApi;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Interfaces;
using WhatsappBusiness.CloudApi.Messages.Requests;

namespace Logix.MVC.Areas.WA.Controllers
{
 
    public class WhatsappService: IWhatsappService
    {
        private  WhatsAppBusinessCloudApiConfig whatsAppConfig;
        private readonly IWhatsAppBusinessClient whatsAppBusinessClient;

        public WhatsappService(IOptions<WhatsAppBusinessCloudApiConfig> whatsAppConfig,IWhatsAppBusinessClient whatsAppBusinessClient)
        {
            this.whatsAppConfig = whatsAppConfig.Value;
            this.whatsAppBusinessClient = whatsAppBusinessClient;
        }


        public async Task<dynamic> SendWhatsAppTextMessage(WhatsappTemplateClassVM obj)
        {
            Console.WriteLine("==> ");
            Console.WriteLine(whatsAppConfig.WhatsAppBusinessPhoneNumberId);

            Console.WriteLine(whatsAppConfig.WhatsAppBusinessId);

            TextMessageRequest textMessageRequest = new TextMessageRequest();
            textMessageRequest.To = obj.RecipientPhoneNumber;
            textMessageRequest.Text = new WhatsAppText();
            textMessageRequest.Text.Body = PrepareMessageUseDictinary(obj.DataMessage, obj.WaTemplateMessageValue.Message);
            
            textMessageRequest.Text.PreviewUrl = false;

            var results = await whatsAppBusinessClient.SendTextMessageAsync(textMessageRequest);
          
            return results;
        }

        public async Task<dynamic> sendWhatsAppMessage(WhatsappTemplateClassVM obj)
        {
            if (obj.HasDocument) {

               
                return await DocumentMessageByUrl(obj);
            }


            return await SendWhatsAppTextMessage(obj);
        }
      
        public async Task<dynamic> InteractiveListMessage(SendTextMessageViewModel sendTextMessageViewModel)
        {
            InteractiveListMessageRequest interactiveListMessage = new InteractiveListMessageRequest();
            interactiveListMessage.To = "967774145082";
            interactiveListMessage.Interactive = new InteractiveListMessage();

            interactiveListMessage.Interactive.Header = new Header();
            interactiveListMessage.Interactive.Header.Type = "text";
            interactiveListMessage.Interactive.Header.Text = "List Header Sample Test";

            interactiveListMessage.Interactive.Body = new ListBody();
            //interactiveListMessage.Interactive.Body.Text = "List Message Body";
            interactiveListMessage.Interactive.Body.Text = PrepareCustomMessage(sendTextMessageViewModel.ListText, sendTextMessageViewModel.Template);

            interactiveListMessage.Interactive.Footer = new Footer();
            interactiveListMessage.Interactive.Footer.Text = "List Footer Sample Test";

            interactiveListMessage.Interactive.Action = new ListAction();
            interactiveListMessage.Interactive.Action.Button = "Send";
            interactiveListMessage.Interactive.Action.Sections = new List<Section>()
{
    new Section()
    {
        Title = "Category A",
        Rows = new List<Row>()
        {
            new Row()
            {
                Id = "Item_A1",
                Title = "Apples",
                Description = "Enjoy fruits for free"
            },
            new Row()
            {
                Id = "Item_A2",
                Title = "Tangerines",
                Description = "Enjoy fruits for free"
            },
        },
    },
    new Section()
    {
        Title = "Category B",
        Rows = new List<Row>()
        {
            new Row()
            {
                Id = "Item_B1",
                Title = "2JZ",
                Description = "Engine discounts"
            },
            new Row()
            {
                Id = "Item_2",
                Title = "1JZ",
                Description = "Engine discounts"
            },
        }
    }
};

            var results = await whatsAppBusinessClient.SendInteractiveListMessageAsync(interactiveListMessage);



            return results;
        }

       
        public async Task<dynamic> InteractiveBTNMessage()
        {
            InteractiveReplyButtonMessageRequest interactiveReplyButtonMessage = new InteractiveReplyButtonMessageRequest();
            interactiveReplyButtonMessage.To = "967774145082";
            interactiveReplyButtonMessage.Interactive = new InteractiveReplyButtonMessage();

            interactiveReplyButtonMessage.Interactive.Body = new ReplyButtonBody();
            interactiveReplyButtonMessage.Interactive.Body.Text = "Reply Button Body";

            interactiveReplyButtonMessage.Interactive.Action = new ReplyButtonAction();
            interactiveReplyButtonMessage.Interactive.Action.Buttons = new List<ReplyButton>()
            {
                new ReplyButton()
                {
                    Type = "postback",
                    Reply = new Reply()
                    {
                        Id = "SAMPLE_1_CLICK",
                        Title = "on time"

                    }
                },

                    new ReplyButton()
                    {
                        Type = "reply",
                        Reply = new Reply()
                        {
                            Id = "SAMPLE_2_CLICK",
                            Title = "LATER"


                        }
                    }
                };

            var results = await whatsAppBusinessClient.SendInteractiveReplyButtonMessageAsync(interactiveReplyButtonMessage);


            return results;
        }

        
        public async Task<dynamic> ImageMessageByUrl(SendTextMessageViewModel obj)
        {
            ImageMessageByUrlRequest message = new ImageMessageByUrlRequest();
            message.To = "967774145082";
            message.Image = new MediaImageUrl();

            message.Image.Link = "https://image.similarpng.com/very-thumbnail/2022/07/Hand-drawn-camera-isolated-on-transparent-background-PNG.png";
            // message.Image.Link = "https://localhost:44349/Application_Files/MediaUploads/splash_logo.png";  
            message.Image.Caption = PrepareCustomMessage(obj.ListText, obj.Template);

        
            var results = await whatsAppBusinessClient.SendImageAttachmentMessageByUrlAsync(message);

            return results;
        }

        
        public async Task<dynamic> DocumentMessageByUrl(WhatsappTemplateClassVM obj)
        {
            DocumentMessageByUrlRequest message = new DocumentMessageByUrlRequest();
            message.To = obj.RecipientPhoneNumber;
            message.Document = new MediaDocumentUrl();

            //message.Document.Link = "https://www.pdf995.com/samples/pdf.pdf";
            message.Document.Link = obj.DocumentUrl;
            message.Document.Caption = PrepareMessageUseDictinary(obj.DataMessage, obj.WaTemplateMessageValue.Message);

            message.Document.Filename = obj.DocumentUrl.Substring(obj.DocumentUrl.LastIndexOf('/') + 1);


            var results = await whatsAppBusinessClient.SendDocumentAttachmentMessageByUrlAsync(message);

            return results;
        }

       

        public async Task<dynamic> CustomMessage(List<string> textList, string message)
        {

            //            [
            //  "طلب عرض",
            //"looking",
            //"fine",
            //"9000",
            //"1233forest"
            //]

            //List<string> textList= new List<string>();
            //textList.Add("1");
            //textList.Add("2");
            //textList.Add("3");
            //textList.Add("4");
            //textList.Add("5");
            //textList.Add("6");
            //string inputString = "This is a {{1}} input string. The word '{{2}}' appears {{3}} multiple {{4}} times in this string.";
            string inputString = PrepareCustomMessage(textList, message);

            //string targetWord = "{{";
            //int count = CountOccurrences(inputString, targetWord);
            //for(int i =0; i < count;i++)
            //{
            //    string temp = textList[i];
            //    inputString = inputString.Replace("{{"+(i+1)+"}}", temp);
            //}
            return new { message = inputString };
        }

        static string PrepareCustomMessage(List<string> textList, string message)
        {
            string inputString = message;


            string targetWord = "{{";
            int count = CountOccurrences(inputString, targetWord);
            for (int i = 0; i < count; i++)
            {
                string temp = textList[i];
                inputString = inputString.Replace("{{" + (i + 1) + "}}", temp);
            }
            return inputString;
        }
        static int CountOccurrences(string inputString, string targetWord)
        {
            int count = 0;
            int index = 0;

            while ((index = inputString.IndexOf(targetWord, index, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                count++;
                index += targetWord.Length;
            }

            return count;
        }
        static string PrepareMessageUseDictinary(object dataMessage, string message)
        {
            Dictionary<string, object> dictionary = ObjectToDictionary(dataMessage);
            foreach (var kvp in dictionary)
            {
                if (kvp.Value != null)
                {
                    message = message.Replace("{{" + kvp.Key + "}}", kvp.Value.ToString());

                }

            }


            return message;
        }



        static Dictionary<string, object> ObjectToDictionary(object obj)
        {
            Type type = obj.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            Dictionary<string, object> dictionary = new Dictionary<string, object>();

            foreach (PropertyInfo property in properties)
            {
                string propertyName = property.Name;
                object propertyValue = property.GetValue(obj);

                dictionary.Add(propertyName, propertyValue);
            }

            return dictionary;
        }

    }





}
//{
//    "recipientPhoneNumber": "967774145082",
//  "message": "string",
//  "template": "This is a {{1}} input string. The word '{{2}}' appears {{3}} multiple {{4}} times in this string.",
//  "listText":[
//  "طلب عرض",
//"looking",
//"fine",
//"9000",
//"1233forest"
//]
//}



