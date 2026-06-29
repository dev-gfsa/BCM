using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IServices.WF
{
    public interface IWfStepsTransactionService : IGenericQueryService<WfStepsTransactionDto, WfStepsTransactionsVw>, IGenericWriteService<WfStepsTransactionDto, WfStepsTransactionEditDto>
    {
    }
}
