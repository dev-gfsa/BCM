using Logix.Application.DTOs.WA;
using Logix.Application.Wrapper;

namespace Logix.Application.Interfaces.IServices.WA
{
    public interface IWhatsappBusinessService
    {
        public Task<IResult<WhatsappResponceDto>> SendWhatsappMessage(WhatsappBusinessDataSendDto entiry, long screen_id, CancellationToken cancellationToken = default);
        public Task<IResult<WhatsappResponceDto>> SendWhatsappDirectMessage(WhatsappBusinessDataSendDto entiry, long screen_id, CancellationToken cancellationToken = default);
    }
}
