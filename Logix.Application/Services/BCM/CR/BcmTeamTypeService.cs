using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CR;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CR;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Services.BCM.CR
{
    public class BcmTeamTypeService : GenericQueryService<BcmTeamType, BcmTeamTypeDto, BcmTeamType>, IBcmTeamTypeService //BcmTeamType 
    {
        private readonly IBCMCRRepositoryManager _bcmTeamTypeRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmTeamTypeService(IQueryRepository<BcmTeamType> queryRepository, IBCMCRRepositoryManager teamTypeRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmTeamTypeRepositoryManager = teamTypeRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmTeamTypeAddDto>> Add(BcmTeamTypeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmTeamTypeAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmTeamType>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.ModifiedOn = DateTime.UtcNow;

                var newEntity = await _bcmTeamTypeRepositoryManager.BcmTeamTypeRepository.AddAndReturn(item);

                await _bcmTeamTypeRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmTeamTypeAddDto>(newEntity);


                return await Result<BcmTeamTypeAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmTeamTypeAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmTeamTypeEditDto>> Update(BcmTeamTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmTeamTypeEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmTeamTypeRepositoryManager.BcmTeamTypeRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmTeamTypeEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmTeamTypeRepositoryManager.BcmTeamTypeRepository.Update(item);

            try
            {
                await _bcmTeamTypeRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamTypeEditDto>.SuccessAsync(_mapper.Map<BcmTeamTypeEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmTeamTypeEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmTeamTypeRepositoryManager.BcmTeamTypeRepository.GetById(Id);
            if (item == null) return Result<BcmTeamTypeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmTeamTypeRepositoryManager.BcmTeamTypeRepository.Update(item);
            try
            {
                await _bcmTeamTypeRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamTypeDto>.SuccessAsync(_mapper.Map<BcmTeamTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTeamTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmTeamTypeRepositoryManager.BcmTeamTypeRepository.GetById(Id);
            if (item == null) return Result<BcmTeamTypeDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmTeamTypeRepositoryManager.BcmTeamTypeRepository.Update(item);
            try
            {
                await _bcmTeamTypeRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamTypeDto>.SuccessAsync(_mapper.Map<BcmTeamTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTeamTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
