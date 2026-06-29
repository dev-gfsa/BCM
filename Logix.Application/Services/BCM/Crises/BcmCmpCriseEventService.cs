using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;


namespace Logix.Application.Services.BCM.Crises
{
    public class BcmCmpCriseEventService : GenericQueryService<BcmCmpCriseEvent, BcmCmpCriseEventDto, BcmCmpCriseEventVw>, IBcmCmpCriseEventService

    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IBCMMainRepositoryManager _maintainRepositoryManager;
        private readonly IBCMCRServiceManager _crLikeLookUpServiceManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly IQueryRepository<BcmCmpCriseEvent> _queryRepository;
        public BcmCmpCriseEventService(IQueryRepository<BcmCmpCriseEvent> queryRepository, IMapper mapper,
            IBCMMainRepositoryManager mainRepositoryManager
            , IBCMCrisesRepositoryManager bCMCrisesRepositoryManager,
             IBCMCRServiceManager crLikeLookUpServiceManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._maintainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this._queryRepository = queryRepository;
            this._crLikeLookUpServiceManager = crLikeLookUpServiceManager;
        }


        public async Task<IResult<BcmCmpCriseEventAddDto>> Add(BcmCmpCriseEventAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCriseEventAddDto>.FailAsync($"faild Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpCriseEvent>(entity);
                item.IsDeleted = false;
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                var result = await _repositoryManager.BcmCmpCriseEventRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var tem = _mapper.Map<BcmCmpCriseEventAddDto>(item);

                return await Result<BcmCmpCriseEventAddDto>.SuccessAsync(tem);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCriseEventAddDto>.FailAsync($"faild Add,{ex}");
            }
        }

        public async Task<IResult<IEnumerable<BcmCmpClassification>>> BcmCmpClassificationCharts(CancellationToken cancellationToken = default)
        {
            try
            {
                var BcmCmpClassification = await _repositoryManager.BcmCmpCriseTypeRepository
                    .GetAll(u => u.IsDeleted == false);

                var Crises = await _repositoryManager.BcmCmpCriseEventRepository
                    .GetAll(x => x.IsDeleted == false);

                if (!BcmCmpClassification.Any() || !Crises.Any())
                    return await Result<IEnumerable<BcmCmpClassification>>.SuccessAsync(new List<BcmCmpClassification>(), "No records found");

                var result = BcmCmpClassification
                    .GroupJoin(
                        Crises,
                        s => s.Id,
                        a => a.Type,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new BcmCmpClassification
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,
                        Color = t.s.Color,
                        Count = t.numberrequest.Count()
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList();

                return await Result<IEnumerable<BcmCmpClassification>>.SuccessAsync(result, "Records retrieved");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<BcmCmpClassification>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }
        }

        public async Task<IResult<IEnumerable<ImpactMatrices>>> CrisesImpactMatricesVwCharts(CancellationToken cancellationToken = default)
        {
            try
            {


                var result = await _queryRepository.GetAllFrom<ImpactMatricesVw>();
                var results = result.ToList();
                var impactLikelyhood = await _crLikeLookUpServiceManager.BcmCrLikelyHoodLookUpService.GetAll(u => u.IsDeleted == false);

                if (!result.Any() || impactLikelyhood.Data.Count()==0)
                    return await Result<IEnumerable<ImpactMatrices>>.SuccessAsync(new List<ImpactMatrices>(), "No records found");

                var impactLikelyhoods = impactLikelyhood.Data.OrderBy(m => -m.Value).ToList();

                var impactArray = impactLikelyhoods.Select(x => new ImpactMatrices
                {
                    Id = x.Id,
                    Name = x.Name,
                    Value = x.Value,
                    Impacts = results
                        .Where(d => d.LikelyHoodLookUpId == x.Id)
                        .Select(d => new ImpactsLookUp
                        {
                            Id = d.ImpactsLookUpId,
                            Value = d.ImpactsLookUpValue,
                            Color = d.Color,
                            Count = Convert.ToInt64(d.Nmber)
                        }).OrderBy(m=>-m.Value).ToList()
                }).ToList();

                return await Result<IEnumerable<ImpactMatrices>>.SuccessAsync(impactArray, "Records retrieved successfully");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<ImpactMatrices>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }
        }

        public async Task<IResult<IEnumerable<CrisesStateLookup>>> CrisesStateCharts(CancellationToken cancellationToken = default)
        {
            try
            {
                var CrisesState = await _maintainRepositoryManager.BcmLookupDataRepository
                    .GetAll(u => u.IsDeleted == false && u.BcmLookupCategoryId == 60);


                var Crises = await _repositoryManager.BcmCmpCriseEventRepository
                    .GetAll(x => x.IsDeleted == false);

                if (!CrisesState.Any() || !Crises.Any())
                    return await Result<IEnumerable<CrisesStateLookup>>.SuccessAsync(new List<CrisesStateLookup>(), "No records found");

                var result = CrisesState
                    .GroupJoin(
                        Crises,
                        s => s.Id,
                        a => a.CrisesStateLookup,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new CrisesStateLookup
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,
                        Color = t.s.Color,
                        Count = t.numberrequest.Count()
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList();

                return await Result<IEnumerable<CrisesStateLookup>>.SuccessAsync(result, "Records retrieved");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<CrisesStateLookup>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id <= 0) return await Result.FailAsync($"faild,{Id}");
            try
            {

                var item = await _repositoryManager.BcmCmpCriseEventRepository.GetById(Id);
                if (item == null) return await Result<IResult>.FailAsync($"faild delet ,{Id}");

                item.IsDeleted = true;
                _repositoryManager.BcmCmpCriseEventRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync();
                return await Result<IResult>.SuccessAsync("Success");
            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync($"Fail Exception {ex.Message} ");
            }

        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCriseEventEditDto>> Update(BcmCmpCriseEventEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCriseEventEditDto>.FailAsync($"failed, {entity}");
            try
            {
                var item = await _repositoryManager.BcmCmpCriseEventRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmCmpCriseEventEditDto>.FailAsync($" failed update,{entity}");
                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmCmpCriseEventRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCriseEventEditDto>(item);
                return await Result<BcmCmpCriseEventEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCriseEventEditDto>.FailAsync($"failde update,{ex}");
            }
        }
    }
}
