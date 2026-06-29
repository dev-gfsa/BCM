using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.WCP;
using Logix.Application.Wrapper;

using Logix.Domain.BCM.WCP;

namespace Logix.Application.Services.BCM.WCP

{
    public class BcmTargetAudianceTypeService : GenericQueryService<BcmTargetAudianceType, BcmTargetAudianceTypeDto, BcmTargetAudianceType>, IBcmTargetAudianceTypeService //BcmTargetAudianceType 
    {
        private readonly IBCMWCPRepositoryManager _bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmTargetAudianceTypeService(IQueryRepository<BcmTargetAudianceType> queryRepository, IBCMWCPRepositoryManager wcpRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmWCPRepositoryManager = wcpRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmTargetAudianceTypeAddDto>> Add(BcmTargetAudianceTypeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmTargetAudianceTypeAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmTargetAudianceType>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmWCPRepositoryManager.BcmTargetAudianceTypeRepository.AddAndReturn(item);

                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmTargetAudianceTypeAddDto>(newEntity);


                return await Result<BcmTargetAudianceTypeAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmTargetAudianceTypeAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmTargetAudianceTypeEditDto>> Update(BcmTargetAudianceTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmTargetAudianceTypeEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmWCPRepositoryManager.BcmTargetAudianceTypeRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmTargetAudianceTypeEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmWCPRepositoryManager.BcmTargetAudianceTypeRepository.Update(item);

            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTargetAudianceTypeEditDto>.SuccessAsync(_mapper.Map<BcmTargetAudianceTypeEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmTargetAudianceTypeEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmTargetAudianceTypeRepository.GetById(Id);
            if (item == null) return Result<BcmTargetAudianceTypeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmTargetAudianceTypeRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTargetAudianceTypeDto>.SuccessAsync(_mapper.Map<BcmTargetAudianceTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTargetAudianceTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmTargetAudianceTypeRepository.GetById(Id);
            if (item == null) return Result<BcmTargetAudianceTypeDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmTargetAudianceTypeRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTargetAudianceTypeDto>.SuccessAsync(_mapper.Map<BcmTargetAudianceTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTargetAudianceTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

