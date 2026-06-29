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
    public class BcmBcpScopeTypeService : GenericQueryService<BcmBcpScopeType, BcmBcpScopeTypeDto, BcmBcpScopeType>, IBcmBcpScopeTypeService //BcpScopeType 
    {
        private readonly IBCMBCPRepositoryManager _bCMBCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBcpScopeTypeService(IQueryRepository<BcmBcpScopeType> queryRepository, IBCMBCPRepositoryManager BCPRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBCPRepositoryManager = BCPRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBcpScopeTypeAddDto>> Add(BcmBcpScopeTypeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcpScopeTypeAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBcpScopeType>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBCPRepositoryManager.BcmBcpScopeTypeRepository.AddAndReturn(item);

                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcpScopeTypeAddDto>(newEntity);


                return await Result<BcmBcpScopeTypeAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBcpScopeTypeAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBcpScopeTypeEditDto>> Update(BcmBcpScopeTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcpScopeTypeEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBCPRepositoryManager.BcmBcpScopeTypeRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBcpScopeTypeEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBCPRepositoryManager.BcmBcpScopeTypeRepository.Update(item);

            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpScopeTypeEditDto>.SuccessAsync(_mapper.Map<BcmBcpScopeTypeEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcpScopeTypeEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBCPRepositoryManager.BcmBcpScopeTypeRepository.GetById(Id);
            if (item == null) return Result<BcmBcpScopeTypeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBCPRepositoryManager.BcmBcpScopeTypeRepository.Update(item);
            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpScopeTypeDto>.SuccessAsync(_mapper.Map<BcmBcpScopeTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcpScopeTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBCPRepositoryManager.BcmBcpScopeTypeRepository.GetById(Id);
            if (item == null) return Result<BcmBcpScopeTypeDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBCPRepositoryManager.BcmBcpScopeTypeRepository.Update(item);
            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpScopeTypeDto>.SuccessAsync(_mapper.Map<BcmBcpScopeTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcpScopeTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
