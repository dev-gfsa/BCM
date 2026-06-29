using Logix.Application.DTOs.WA;
using Logix.Application.Interfaces.IRepositories.WA;
using WhatsappBusiness.CloudApi.Interfaces;
using WhatsappBusiness.CloudApi.Messages.Requests;

namespace Logix.Infrastructure.Repositories.WA
{
    public class WhatsappBusinessRepository : IWhatsappBusinessRepository
    {
        private readonly IWhatsAppBusinessClient whatsAppBusinessClient;

        public WhatsappBusinessRepository(IWhatsAppBusinessClient whatsAppBusinessClient)
        {
            this.whatsAppBusinessClient = whatsAppBusinessClient;
        }

        public async Task<WhatsappResponceDto> SendMessage(WhatsappBusinessDataSendModel entity)
        {

            TextMessageRequest textMessageRequest = new TextMessageRequest();

            try
            {
                textMessageRequest.To = entity.RecipientPhoneNumber;
                textMessageRequest.Text = new WhatsAppText();
                textMessageRequest.Text.Body = entity.TextMessage;
                textMessageRequest.Text.PreviewUrl = false;
                var results = await whatsAppBusinessClient.SendTextMessageAsync(textMessageRequest);
                return new WhatsappResponceDto
                {
                    Message = results.MessagingProduct,
                    Success = true,
                    Status = 2200

                };
            }
            catch (Exception exc)
            {
                return new WhatsappResponceDto
                {
                    Message = exc.Message,
                    Success = false,
                    Status = 4404

                };

            }
        }

        public async Task<WhatsappResponceDto> SendDocumentMessageByUrl(WhatsappBusinessDataSendModel entity)
        {

            DocumentMessageByUrlRequest message = new DocumentMessageByUrlRequest();



            try
            {
                message.To = entity.RecipientPhoneNumber;
                message.Document = new MediaDocumentUrl();

                //message.Document.Link = "https://www.pdf995.com/samples/pdf.pdf";
                message.Document.Link = entity.DocumentUrl;
                message.Document.Caption = entity.TextMessage;

                //PrepareMessageUseDictinary(obj.DataMessage, obj.WaTemplateMessageValue.Message);

                message.Document.Filename = entity.Filename ?? entity.DocumentUrl.Substring(entity.DocumentUrl.LastIndexOf('/') + 1);

                //.Substring(obj.DocumentUrl.LastIndexOf('/') + 1);

                var results = await whatsAppBusinessClient.SendDocumentAttachmentMessageByUrlAsync(message);

                return new WhatsappResponceDto
                {
                    Message = results.MessagingProduct,
                    Success = true,
                    Status = 2200

                };
            }
            catch (Exception exc)
            {
                return new WhatsappResponceDto
                {
                    Message = exc.Message,
                    Success = false,
                    Status = 4404

                };

            }
        }


    }
}
