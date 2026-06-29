using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.BCM.FRP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Services.BCM.FRP

{
    public class BcmFrpRecoveryScenarioService : GenericQueryService<BcmFrpRecoveryScenario, BcmFrpRecoveryScenarioDto, BcmFrpRecoveryScenariosVw>, IBcmFrpRecoveryScenarioService //BcmFrpRecoveryScenario 
    {
        private readonly IBCMFRPRepositoryManager _bcmFRPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmFrpRecoveryScenarioService(IQueryRepository<BcmFrpRecoveryScenario> queryRepository, IBCMFRPRepositoryManager frpRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmFRPRepositoryManager = frpRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmFrpRecoveryScenarioDto>> Add(BcmFrpRecoveryScenarioDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmFrpRecoveryScenarioDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmFrpRecoveryScenario>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmFRPRepositoryManager.BcmFrpRecoveryScenarioRepository.AddAndReturn(item);

                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmFrpRecoveryScenarioDto>(newEntity);


                return await Result<BcmFrpRecoveryScenarioDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmFrpRecoveryScenarioDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmFrpRecoveryScenarioEditDto>> Update(BcmFrpRecoveryScenarioEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmFrpRecoveryScenarioEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmFRPRepositoryManager.BcmFrpRecoveryScenarioRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmFrpRecoveryScenarioEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmFRPRepositoryManager.BcmFrpRecoveryScenarioRepository.Update(item);

            try
            {
                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFrpRecoveryScenarioEditDto>.SuccessAsync(_mapper.Map<BcmFrpRecoveryScenarioEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmFrpRecoveryScenarioEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmFRPRepositoryManager.BcmFrpRecoveryScenarioRepository.GetById(Id);
            if (item == null) return Result<BcmFrpRecoveryScenarioDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmFRPRepositoryManager.BcmFrpRecoveryScenarioRepository.Update(item);
            try
            {
                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFrpRecoveryScenarioDto>.SuccessAsync(_mapper.Map<BcmFrpRecoveryScenarioDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmFrpRecoveryScenarioDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmFRPRepositoryManager.BcmFrpRecoveryScenarioRepository.GetById(Id);
            if (item == null) return Result<BcmFrpRecoveryScenarioDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmFRPRepositoryManager.BcmFrpRecoveryScenarioRepository.Update(item);
            try
            {
                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFrpRecoveryScenarioDto>.SuccessAsync(_mapper.Map<BcmFrpRecoveryScenarioDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmFrpRecoveryScenarioDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}

