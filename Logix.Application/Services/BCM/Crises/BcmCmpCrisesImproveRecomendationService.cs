using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Services.BCM.Crises
{
    public class BcmCmpCrisesImproveRecomendationService : GenericQueryService<BcmCmpCrisesImproveRecomendation, BcmCmpCrisesImproveRecomendationDto, BcmCmpCrisesImproveRecomendationVw>, IBcmCmpCrisesImproveRecomendationService
    {
        private readonly IBCMCrisesRepositoryManager _criserepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpCrisesImproveRecomendationService(IQueryRepository<BcmCmpCrisesImproveRecomendation> queryRepository, IBCMCrisesRepositoryManager crisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._criserepositoryManager = crisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpCrisesImproveRecomendationAddDto>> Add(BcmCmpCrisesImproveRecomendationAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCrisesImproveRecomendationAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmpCrisesImproveRecomendation>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.IsDeleted = false;

                var newEntity = await _criserepositoryManager.BcmCmpCrisesImproveRecomendationRepository.AddAndReturn(item);

                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmpCrisesImproveRecomendationAddDto>(newEntity);


                return await Result<BcmCmpCrisesImproveRecomendationAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmpCrisesImproveRecomendationAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id <= 0) return await Result<IResult>.FailAsync($"not pass ID,{Id}");

            try
            {
                var item = await _criserepositoryManager.BcmCmpCrisesImproveRecomendationRepository.GetById(Id);
                if (item == null) return await Result<IResult>.FailAsync($"There is no item that has this identifier ,{Id} ");

                item.IsDeleted = true;
                _criserepositoryManager.BcmCmpCrisesImproveRecomendationRepository.Update(item);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var MapResult = _mapper.Map<BcmCmpCrisesImproveRecomendationDto>(item);
                return await Result<BcmCmpCrisesImproveRecomendationDto>.SuccessAsync($"succeeded Deleted {MapResult}");

            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCrisesImproveRecomendationAddDto>.FailAsync($"Exception Remove ==== {ex.Message} =====");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCrisesImproveRecomendationEditDto>> Update(BcmCmpCrisesImproveRecomendationEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCrisesImproveRecomendationEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");



            try
            {
                var id = entity.Id;
                var item = await _criserepositoryManager.BcmCmpCrisesImproveRecomendationRepository.GetById(id);
                if (item == null) return await Result<BcmCmpCrisesImproveRecomendationEditDto>.FailAsync($"identifier Edi{item}");

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _criserepositoryManager.BcmCmpCrisesImproveRecomendationRepository.Update(item);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var NewMap = _mapper.Map<BcmCmpCrisesImproveRecomendationEditDto>(item);
                return await Result<BcmCmpCrisesImproveRecomendationEditDto>.SuccessAsync(NewMap);



            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCrisesImproveRecomendationEditDto>.FailAsync($"Exception Edi ==== {ex.Message} =====");
            }
        }
    }
}
