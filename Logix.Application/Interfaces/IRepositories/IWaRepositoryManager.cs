using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.WA;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IWaRepositoryManager
    {
        IWaWhatsappSettingRepository WaWhatsappSettingRepository { get; }
        IWaTemplateMessageValueRepository WaTemplateMessageValueRepository { get; }
        IWaTemplateMessageRepository WaTemplateMessageRepository { get; }
        IWaDirectMessageRepository WaDirectMessageRepository { get; }
        IWhatsappBusinessRepository WhatsappBusinessRepository { get; }

        IUnitOfWork UnitOfWork { get; }
    }
}
