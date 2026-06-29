using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class SysDynamicAttributeService : GenericQueryService<SysDynamicAttribute, SysDynamicAttributeDto, SysDynamicAttributesVw>, ISysDynamicAttributeService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IQueryRepository<SysDynamicAttribute> myQueryRepository;

        public SysDynamicAttributeService(IQueryRepository<SysDynamicAttribute> queryRepository,
            IMapper mapper,
            IMainRepositoryManager mainRepositoryManager,
            ISessionHelper session,
            ILocalizationService localization,
            IQueryRepository<SysDynamicAttribute> myQueryRepository) : base(queryRepository, mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this.myQueryRepository = myQueryRepository;
            this.localization = localization;
        }

        public Task<IResult<SysDynamicAttributeDto>> Add(SysDynamicAttributeDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<SysDynamicAttributeDataTypeDto>>> GetAttributeTypes(CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await myQueryRepository.GetAllFrom<SysDynamicAttributeDataType>();
                if (items == null) return await Result<IEnumerable<SysDynamicAttributeDataTypeDto>>.FailAsync($"{localization.GetResource1("NoData")}");

                var mapItems = _mapper.Map<IEnumerable<SysDynamicAttributeDataTypeDto>>(items);
                return await Result<IEnumerable<SysDynamicAttributeDataTypeDto>>.SuccessAsync(mapItems, "");
            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<SysDynamicAttributeDataTypeDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<SysDynamicAttributeEditDto>> Update(SysDynamicAttributeEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
