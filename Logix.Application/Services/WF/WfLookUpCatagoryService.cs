using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WF;
using Logix.Application.Wrapper;
using Logix.Domain.WF;

namespace Logix.Application.Services.WF
{
    public class WfLookUpCatagoryService : GenericQueryService<WfLookUpCatagory, WfLookUpCatagoryDto, WfLookUpCatagory>, IWfLookUpCatagoryService
    {
        public WfLookUpCatagoryService(IQueryRepository<WfLookUpCatagory> queryRepository, IMapper mapper) : base(queryRepository, mapper)
        {
        }

        public Task<IResult<WfLookUpCatagoryDto>> Add(WfLookUpCatagoryDto entity, CancellationToken cancellationToken = default)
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

        public Task<IResult<WfLookUpCatagoryDto>> Update(WfLookUpCatagoryDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
