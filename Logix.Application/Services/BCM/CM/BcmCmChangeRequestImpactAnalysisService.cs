using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Services.BCM.CM
{
    public class BcmCmChangeRequestImpactAnalysisService : GenericQueryService<BcmCmChangeRequestImpactAnalysis, BcmCmChangeRequestImpactAnalysisDto, BcmCmChangeRequestImpactAnalysisVw>, IBcmCmChangeRequestImpactAnalysisService
    {
        private readonly IBCMChangeManagemntRepositoryManager _ChangeManagemntrepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmChangeRequestImpactAnalysisService(IQueryRepository<BcmCmChangeRequestImpactAnalysis> queryRepository, IMapper mapper, IBCMChangeManagemntRepositoryManager RepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._ChangeManagemntrepositoryManager = RepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmChangeRequestImpactAnalysisAddDto>> Add(BcmCmChangeRequestImpactAnalysisAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmChangeRequestImpactAnalysisAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            //var result = await _ChangeManagemntrepositoryManager.BcmCmChangeRequestImpactAnalysisRepository
            //  .GetAll(u => u.IsDeleted == false && u.ChgRequestId == entity.ChgRequestId);

            //if (result.Any())
            //{
            //    return await Result<BcmCmChangeRequestImpactAnalysisAddDto>
            //        .FailAsync("You cannot repeat the analysis for this change request because it already exists.");
            //}

            try
            {
                var item = _mapper.Map<BcmCmChangeRequestImpactAnalysis>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _ChangeManagemntrepositoryManager.BcmCmChangeRequestImpactAnalysisRepository.AddAndReturn(item);

                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmChangeRequestImpactAnalysisAddDto>(newEntity);


                return await Result<BcmCmChangeRequestImpactAnalysisAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmChangeRequestImpactAnalysisAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _ChangeManagemntrepositoryManager.BcmCmChangeRequestImpactAnalysisRepository.GetById(Id);
            if (item == null) return Result<BcmCmChangeRequestImpactAnalysisDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _ChangeManagemntrepositoryManager.BcmCmChangeRequestImpactAnalysisRepository.Update(item);
            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmChangeRequestImpactAnalysisDto>.SuccessAsync(_mapper.Map<BcmCmChangeRequestImpactAnalysisDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCmChangeRequestImpactAnalysisDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmChangeRequestImpactAnalysisEditDto>> Update(BcmCmChangeRequestImpactAnalysisEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmChangeRequestImpactAnalysisEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _ChangeManagemntrepositoryManager.BcmCmChangeRequestImpactAnalysisRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCmChangeRequestImpactAnalysisEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _ChangeManagemntrepositoryManager.BcmCmChangeRequestImpactAnalysisRepository.Update(item);

            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmChangeRequestImpactAnalysisEditDto>.SuccessAsync(_mapper.Map<BcmCmChangeRequestImpactAnalysisEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCmChangeRequestImpactAnalysisEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
