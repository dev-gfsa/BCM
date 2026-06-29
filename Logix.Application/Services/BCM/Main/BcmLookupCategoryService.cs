using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Main;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Services.BCM.Main
{
    public class BcmLookupCategoryService : GenericQueryService<BcmLookupCategory, BcmLookupCategoryDto, BcmLookupCategory>, IBcmLookupCategoryService //LookupCategory 
    {
        private readonly IBCMMainRepositoryManager _bCMMainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmLookupCategoryService(IQueryRepository<BcmLookupCategory> queryRepository, IBCMMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bCMMainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmLookupCategoryAddDto>> Add(BcmLookupCategoryAddDto entity, CancellationToken cancellationToken = default)
        {
            return await Result<BcmLookupCategoryAddDto>.FailAsync($"Access Denied");
        }

        public async Task<IResult<BcmLookupCategoryEditDto>> Update(BcmLookupCategoryEditDto entity, CancellationToken cancellationToken = default)
        {
            return await Result<BcmLookupCategoryEditDto>.FailAsync($"Access Denied");
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            return await Result<BcmLookupCategoryDto>.FailAsync($"Access Denied");
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            return await Result<BcmLookupCategoryDto>.FailAsync($"Access Denied");
        }
    }
}
