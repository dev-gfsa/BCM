using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.BCP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Services.BCM.BCP
{
    public class BcmBcpRecoveryActivityService : GenericQueryService<BcmBcpRecoveryActivity, BcmBcpRecoveryActivityDto, BcmBcpRecoveryActivity>, IBcmBcpRecoveryActivityService //BcpRecoveryActivity 
    {
        private readonly IBCMBCPRepositoryManager _bCMBCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBcpRecoveryActivityService(IQueryRepository<BcmBcpRecoveryActivity> queryRepository, IBCMBCPRepositoryManager BCPRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBCPRepositoryManager = BCPRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBcpRecoveryActivityAddDto>> Add(BcmBcpRecoveryActivityAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcpRecoveryActivityAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBcpRecoveryActivity>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBCPRepositoryManager.BcmBcpRecoveryActivityRepository.AddAndReturn(item);

                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcpRecoveryActivityAddDto>(newEntity);


                return await Result<BcmBcpRecoveryActivityAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBcpRecoveryActivityAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBcpRecoveryActivityEditDto>> Update(BcmBcpRecoveryActivityEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcpRecoveryActivityEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBCPRepositoryManager.BcmBcpRecoveryActivityRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBcpRecoveryActivityEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBCPRepositoryManager.BcmBcpRecoveryActivityRepository.Update(item);

            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpRecoveryActivityEditDto>.SuccessAsync(_mapper.Map<BcmBcpRecoveryActivityEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcpRecoveryActivityEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBCPRepositoryManager.BcmBcpRecoveryActivityRepository.GetById(Id);
            if (item == null) return Result<BcmBcpRecoveryActivityDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBCPRepositoryManager.BcmBcpRecoveryActivityRepository.Update(item);
            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpRecoveryActivityDto>.SuccessAsync(_mapper.Map<BcmBcpRecoveryActivityDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcpRecoveryActivityDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBCPRepositoryManager.BcmBcpRecoveryActivityRepository.GetById(Id);
            if (item == null) return Result<BcmBcpRecoveryActivityDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBCPRepositoryManager.BcmBcpRecoveryActivityRepository.Update(item);
            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpRecoveryActivityDto>.SuccessAsync(_mapper.Map<BcmBcpRecoveryActivityDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcpRecoveryActivityDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
