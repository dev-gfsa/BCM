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
    public class BcmRecoveryProcedureMatrixService : GenericQueryService<BcmRecoveryProcedureMatrix, BcmRecoveryProcedureMatrixDto, BcmRecoveryProcedureMatrix>, IBcmRecoveryProcedureMatrixService //RecoveryProcedureMatrix 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmRecoveryProcedureMatrixService(IQueryRepository<BcmRecoveryProcedureMatrix> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmRecoveryProcedureMatrixAddDto>> Add(BcmRecoveryProcedureMatrixAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRecoveryProcedureMatrixAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmRecoveryProcedureMatrix>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmRecoveryProcedureMatrixAddDto>(newEntity);


                return await Result<BcmRecoveryProcedureMatrixAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmRecoveryProcedureMatrixAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmRecoveryProcedureMatrixEditDto>> Update(BcmRecoveryProcedureMatrixEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRecoveryProcedureMatrixEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmRecoveryProcedureMatrixEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRecoveryProcedureMatrixEditDto>.SuccessAsync(_mapper.Map<BcmRecoveryProcedureMatrixEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmRecoveryProcedureMatrixEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixRepository.GetById(Id);
            if (item == null) return Result<BcmRecoveryProcedureMatrixDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRecoveryProcedureMatrixDto>.SuccessAsync(_mapper.Map<BcmRecoveryProcedureMatrixDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRecoveryProcedureMatrixDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixRepository.GetById(Id);
            if (item == null) return Result<BcmRecoveryProcedureMatrixDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmRecoveryProcedureMatrixRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRecoveryProcedureMatrixDto>.SuccessAsync(_mapper.Map<BcmRecoveryProcedureMatrixDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRecoveryProcedureMatrixDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
