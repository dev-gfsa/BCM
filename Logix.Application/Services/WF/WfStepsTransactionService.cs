using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WF;
using Logix.Application.Wrapper;
using Logix.Domain.WF;

namespace Logix.Application.Services.WF
{
    public class WfStepsTransactionService : GenericQueryService<WfStepsTransaction, WfStepsTransactionDto, WfStepsTransactionsVw>, IWfStepsTransactionService
    {
        public WfStepsTransactionService(IQueryRepository<WfStepsTransaction> queryRepository, IMapper mapper) : base(queryRepository, mapper)
        {
        }

        public Task<IResult<WfStepsTransactionDto>> Add(WfStepsTransactionDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<WfStepsTransactionEditDto>> Update(WfStepsTransactionEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
