using AutoMapper;
using iText.Commons.Bouncycastle.Asn1.X509;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Services.BCM.Crises
{
    public class BcmCmpQualitativeAssessmentCheckListService : GenericQueryService<BcmCmpQualitativeAssessmentCheckList, BcmCmpQualitativeAssessmentCheckListDto, BcmCmpQualitativeAssessmentCheckListVw>, IBcmCmpQualitativeAssessmentCheckListService //QualitativeAssessmentCheckList
    {
        private readonly IBCMCrisesRepositoryManager _criserepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpQualitativeAssessmentCheckListService(IQueryRepository<BcmCmpQualitativeAssessmentCheckList> queryRepository, IBCMCrisesRepositoryManager crisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._criserepositoryManager = crisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpQualitativeAssessmentCheckListAddDto>> Add(BcmCmpQualitativeAssessmentCheckListAddDto entity, CancellationToken cancellationToken = default)
        {

            if (entity == null) return await Result<BcmCmpQualitativeAssessmentCheckListAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmpQualitativeAssessmentCheckList>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.IsDeleted = false;

                var newEntity = await _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListRepository.AddAndReturn(item);

                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmpQualitativeAssessmentCheckListAddDto>(newEntity);


                return await Result<BcmCmpQualitativeAssessmentCheckListAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmpQualitativeAssessmentCheckListAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<List<BcmCmpQualitativeAssessmentCheckListDto>>> GetQualitativeAssessment(long CrisesEventId, CancellationToken cancellationToken = default)
        {
            //List<BcmCmpQualitativeAssessmentCheckListDto> list = new List<BcmCmpQualitativeAssessmentCheckListDto>();
            if (CrisesEventId < 0)
            {
                return await Result<List<BcmCmpQualitativeAssessmentCheckListDto>>.FailAsync("Not Found Data");
            }
            try
            {
                var list = await _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListRepository.GetQualitativeAssessment(CrisesEventId);
                return await Result<List<BcmCmpQualitativeAssessmentCheckListDto>>.SuccessAsync(list.ToList(), "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<List<BcmCmpQualitativeAssessmentCheckListDto>>.FailAsync($"EXP in {GetType()}, Message: {exc.Message}");
            }
        }

        //public async  Task<IResult> IsActive(long Id, CancellationToken cancellationToken = default)
        //{
        //    var item = await _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListRepository.GetById(Id);

        //    try
        //    {

        //        if (item == null) return await Result.FailAsync($"Erorr failed IsAtvie this :{Id}");
        //        if (item.IsActive == true)
        //        {
        //            item.IsActive = false;
        //        }
        //        else
        //        {
        //            item.IsActive = true;

        //        }

        //        _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListRepository.Update(item);
        //        await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
        //        var EntityMap =_mapper.Map< BcmCmpQualitativeAssessmentCheckListDto>(item);
        //        return await Result<BcmCmpQualitativeAssessmentCheckListDto?>.SuccessAsync(EntityMap);
        //    }
        //    catch (Exception exc)
        //    {
        //        return await Result.FailAsync($"Erorr Exception in IsAtive ,Masseg{exc.Message}");
        //    }

        //}

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;

                _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListRepository.Update(item);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpQualitativeAssessmentCheckListDto>(item);
                return await Result<BcmCmpQualitativeAssessmentCheckListDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpQualitativeAssessmentCheckListDto>(item);
            return await Result<BcmCmpQualitativeAssessmentCheckListDto?>.FailAsync($"faild delet , massge: {items}");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpQualitativeAssessmentCheckListEditDto>> Update(BcmCmpQualitativeAssessmentCheckListEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpQualitativeAssessmentCheckListEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var id = entity.Id;
                var item = await _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListRepository.GetById(id);
                if (item == null) return await Result<BcmCmpQualitativeAssessmentCheckListEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _criserepositoryManager.BcmCmpQualitativeAssessmentCheckListRepository.Update(item);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpQualitativeAssessmentCheckListEditDto>(item);
                return await Result<BcmCmpQualitativeAssessmentCheckListEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpQualitativeAssessmentCheckListEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
