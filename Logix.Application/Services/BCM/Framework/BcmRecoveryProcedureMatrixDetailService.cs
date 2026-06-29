using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Framework;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Services.BCM.Framework
{
    public class BcmRecoveryProcedureMatrixDetailService : GenericQueryService<BcmRecoveryProcedureMatrixDetail, BcmRecoveryProcedureMatrixDetailDto, BcmRecoveryProcedureMatrixDetail>, IBcmRecoveryProcedureMatrixDetailService //RecoveryProcedureMatrixDetail 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmRecoveryProcedureMatrixDetailService(IQueryRepository<BcmRecoveryProcedureMatrixDetail> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmRecoveryProcedureMatrixDetailAddDto>> Add(BcmRecoveryProcedureMatrixDetailAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRecoveryProcedureMatrixDetailAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmRecoveryProcedureMatrixDetail>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixDetailRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmRecoveryProcedureMatrixDetailAddDto>(newEntity);


                return await Result<BcmRecoveryProcedureMatrixDetailAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmRecoveryProcedureMatrixDetailAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmRecoveryProcedureMatrixDetailEditDto>> Update(BcmRecoveryProcedureMatrixDetailEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRecoveryProcedureMatrixDetailEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixDetailRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmRecoveryProcedureMatrixDetailEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixDetailRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRecoveryProcedureMatrixDetailEditDto>.SuccessAsync(_mapper.Map<BcmRecoveryProcedureMatrixDetailEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmRecoveryProcedureMatrixDetailEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixDetailRepository.GetById(Id);
            if (item == null) return Result<BcmRecoveryProcedureMatrixDetailDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixDetailRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRecoveryProcedureMatrixDetailDto>.SuccessAsync(_mapper.Map<BcmRecoveryProcedureMatrixDetailDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRecoveryProcedureMatrixDetailDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixDetailRepository.GetById(Id);
            if (item == null) return Result<BcmRecoveryProcedureMatrixDetailDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixDetailRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRecoveryProcedureMatrixDetailDto>.SuccessAsync(_mapper.Map<BcmRecoveryProcedureMatrixDetailDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRecoveryProcedureMatrixDetailDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
