using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Pro;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Pro;

namespace Logix.Application.Services.BCM.Pro
{
    public class BcmProActivityService : GenericQueryService<BcmProActivity, BcmProActivityDto, BcmProActivity>, IBcmProActivityService //Activity 
    {
        private readonly IBCMProRepositoryManager _bCMProRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public BcmProActivityService(IQueryRepository<BcmProActivity> queryRepository, IBCMProRepositoryManager ProRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMProRepositoryManager = ProRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmProActivityAddDto>> Add(BcmProActivityAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmProActivityAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");


            try
            {
                var item = _mapper.Map<BcmProActivity>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMProRepositoryManager.BcmProActivityRepository.AddAndReturn(item);

                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmProActivityAddDto>(newEntity);


                return await Result<BcmProActivityAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<BcmProActivityAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmProActivityEditDto>> Update(BcmProActivityEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmProActivityEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMProRepositoryManager.BcmProActivityRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmProActivityEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMProRepositoryManager.BcmProActivityRepository.Update(item);

            try
            {
                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmProActivityEditDto>.SuccessAsync(_mapper.Map<BcmProActivityEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmProActivityEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMProRepositoryManager.BcmProActivityRepository.GetById(Id);
            if (item == null) return Result<BcmProActivityDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMProRepositoryManager.BcmProActivityRepository.Update(item);
            try
            {
                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmProActivityDto>.SuccessAsync(_mapper.Map<BcmProActivityDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmProActivityDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMProRepositoryManager.BcmProActivityRepository.GetById(Id);
            if (item == null) return Result<BcmProActivityDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMProRepositoryManager.BcmProActivityRepository.Update(item);
            try
            {
                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmProActivityDto>.SuccessAsync(_mapper.Map<BcmProActivityDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmProActivityDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
