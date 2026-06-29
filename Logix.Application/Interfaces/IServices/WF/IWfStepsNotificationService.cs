using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IServices.WF
{
    public interface IWfStepsNotificationService : IGenericQueryService<WfStepsNotificationDto, WfStepsNotification>, IGenericWriteService<WfStepsNotificationDto, WfStepsNotificationEditDto>
    {
    }
}
