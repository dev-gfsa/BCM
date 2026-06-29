using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WF;
using Logix.Application.Wrapper;
using Logix.Domain.WF;

namespace Logix.Application.Services.WF
{
    public class WfAppTypeTableService : GenericQueryService<WfAppTypeTable, WfAppTypeTableDto, WfAppTypeTable>, IWfAppTypeTableService
    {
        public WfAppTypeTableService(IQueryRepository<WfAppTypeTable> queryRepository, IMapper mapper) : base(queryRepository, mapper)
        {
        }

        public Task<IResult<WfAppTypeTableDto>> Add(WfAppTypeTableDto entity, CancellationToken cancellationToken = default)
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

        public Task<IResult<WfAppTypeTableDto>> Update(WfAppTypeTableDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
