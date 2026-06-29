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
    public class BcmCmpQualitativeAssessmentCheckListItemService : GenericQueryService<BcmCmpQualitativeAssessmentCheckListItem, BcmCmpQualitativeAssessmentCheckListItemDto, BcmCmpQualitativeAssessmentCheckListItem>, IBcmCmpQualitativeAssessmentCheckListItemService //QualitativeAssessmentCheckListItem
    {
        private readonly IBCMCrisesRepositoryManager _criserepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpQualitativeAssessmentCheckListItemService(IQueryRepository<BcmCmpQualitativeAssessmentCheckListItem> queryRepository, IBCMCrisesRepositoryManager crisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._criserepositoryManager = crisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpQualitativeAssessmentCheckListItemAddDto>> Add(BcmCmpQualitativeAssessmentCheckListItemAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpQualitativeAssessmentCheckListItemAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmpQualitativeAssessmentCheckListItem>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.IsDeleted = false;

                var newEntity = await _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListItemRepository.AddAndReturn(item);

                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmpQualitativeAssessmentCheckListItemAddDto>(newEntity);


                return await Result<BcmCmpQualitativeAssessmentCheckListItemAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmpQualitativeAssessmentCheckListItemAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListItemRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;

                _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListItemRepository.Update(item);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpQualitativeAssessmentCheckListItemDto>(item);
                return await Result<BcmCmpQualitativeAssessmentCheckListItemDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpQualitativeAssessmentCheckListItemDto>(item);
            return await Result<BcmCmpQualitativeAssessmentCheckListItemDto?>.FailAsync($"faild delet , massge: {items}");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpQualitativeAssessmentCheckListItemEditDto>> Update(BcmCmpQualitativeAssessmentCheckListItemEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpQualitativeAssessmentCheckListItemEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var id = entity.Id;
                var item = await _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListItemRepository.GetById(id);
                if (item == null) return await Result<BcmCmpQualitativeAssessmentCheckListItemEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListItemRepository.Update(item);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpQualitativeAssessmentCheckListItemEditDto>(item);
                return await Result<BcmCmpQualitativeAssessmentCheckListItemEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpQualitativeAssessmentCheckListItemEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
