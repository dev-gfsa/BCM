using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WF;
using Logix.Application.Wrapper;
using Logix.Domain.WF;

namespace Logix.Application.Services.WF
{
    public class WfAppGroupService : GenericQueryService<WfAppGroup, WfAppGroupDto, WfAppGroupsVw>, IWfAppGroupService
    {
        public WfAppGroupService(IQueryRepository<WfAppGroup> queryRepository, IMapper mapper) : base(queryRepository, mapper)
        {
        }

        public Task<IResult<WfAppGroupDto>> Add(WfAppGroupDto entity, CancellationToken cancellationToken = default)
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

        public Task<IResult<WfAppGroupEditDto>> Update(WfAppGroupEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
