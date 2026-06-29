using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories;

using Logix.Application.Interfaces.IServices.WF;
using Logix.Application.Wrapper;

using Logix.Domain.WF;

namespace Logix.Application.Services.WF
{
    public class WfStepService : GenericQueryService<WfStep, WfStepDto, WfStepsVw>, IWfStepService
    {
        public WfStepService(IQueryRepository<WfStep> queryRepository, IMapper mapper) : base(queryRepository, mapper)
        {
        }

        public Task<IResult<WfStepDto>> Add(WfStepDto entity, CancellationToken cancellationToken = default)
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

        public Task<IResult<WfStepEditDto>> Update(WfStepEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
