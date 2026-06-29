using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.BIA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Services.BCM.BIA
{
    public class BcmBiaInterRelatedActivityService : GenericQueryService<BcmBiaInterRelatedActivity, BcmBiaInterRelatedActivityDto, BcmBiaInterRelatedActivity>, IBcmBiaInterRelatedActivityService //BiaInterRelatedActivity 
    {
        private readonly IBCMBIARepositoryManager _bCMBIARepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBiaInterRelatedActivityService(IQueryRepository<BcmBiaInterRelatedActivity> queryRepository, IBCMBIARepositoryManager BIARepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBIARepositoryManager = BIARepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBiaInterRelatedActivityAddDto>> Add(BcmBiaInterRelatedActivityAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaInterRelatedActivityAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBiaInterRelatedActivity>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBIARepositoryManager.BcmBiaInterRelatedActivityRepository.AddAndReturn(item);

                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBiaInterRelatedActivityAddDto>(newEntity);


                return await Result<BcmBiaInterRelatedActivityAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBiaInterRelatedActivityAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBiaInterRelatedActivityEditDto>> Update(BcmBiaInterRelatedActivityEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaInterRelatedActivityEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBIARepositoryManager.BcmBiaInterRelatedActivityRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBiaInterRelatedActivityEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBIARepositoryManager.BcmBiaInterRelatedActivityRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaInterRelatedActivityEditDto>.SuccessAsync(_mapper.Map<BcmBiaInterRelatedActivityEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBiaInterRelatedActivityEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaInterRelatedActivityRepository.GetById(Id);
            if (item == null) return Result<BcmBiaInterRelatedActivityDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaInterRelatedActivityRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaInterRelatedActivityDto>.SuccessAsync(_mapper.Map<BcmBiaInterRelatedActivityDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaInterRelatedActivityDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaInterRelatedActivityRepository.GetById(Id);
            if (item == null) return Result<BcmBiaInterRelatedActivityDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaInterRelatedActivityRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaInterRelatedActivityDto>.SuccessAsync(_mapper.Map<BcmBiaInterRelatedActivityDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaInterRelatedActivityDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
