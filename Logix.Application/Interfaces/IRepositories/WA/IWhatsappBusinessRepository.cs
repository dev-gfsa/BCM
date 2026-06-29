using Logix.Application.DTOs.WA;

namespace Logix.Application.Interfaces.IRepositories.WA
{
    public interface IWhatsappBusinessRepository
    {
        public Task<WhatsappResponceDto> SendMessage(WhatsappBusinessDataSendModel entity);
        public Task<WhatsappResponceDto> SendDocumentMessageByUrl(WhatsappBusinessDataSendModel entity);
    }
}
