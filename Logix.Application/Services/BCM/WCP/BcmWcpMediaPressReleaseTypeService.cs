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
    public class BcmWcpMediaPressReleaseTypeService : GenericQueryService<BcmWcpMediaPressReleaseType, BcmWcpMediaPressReleaseTypeDto, BcmWcpMediaPressReleaseType>, IBcmWcpMediaPressReleaseTypeService //BcmWcpMediaPressReleaseType 
    {
        private readonly IBCMWCPRepositoryManager _bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmWcpMediaPressReleaseTypeService(IQueryRepository<BcmWcpMediaPressReleaseType> queryRepository, IBCMWCPRepositoryManager wcpRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmWCPRepositoryManager = wcpRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmWcpMediaPressReleaseTypeAddDto>> Add(BcmWcpMediaPressReleaseTypeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpMediaPressReleaseTypeAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmWcpMediaPressReleaseType>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmWCPRepositoryManager.BcmWcpMediaPressReleaseTypeRepository.AddAndReturn(item);

                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpMediaPressReleaseTypeAddDto>(newEntity);


                return await Result<BcmWcpMediaPressReleaseTypeAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpMediaPressReleaseTypeAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmWcpMediaPressReleaseTypeEditDto>> Update(BcmWcpMediaPressReleaseTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpMediaPressReleaseTypeEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmWCPRepositoryManager.BcmWcpMediaPressReleaseTypeRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmWcpMediaPressReleaseTypeEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmWCPRepositoryManager.BcmWcpMediaPressReleaseTypeRepository.Update(item);

            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpMediaPressReleaseTypeEditDto>.SuccessAsync(_mapper.Map<BcmWcpMediaPressReleaseTypeEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpMediaPressReleaseTypeEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpMediaPressReleaseTypeRepository.GetById(Id);
            if (item == null) return Result<BcmWcpMediaPressReleaseTypeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpMediaPressReleaseTypeRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpMediaPressReleaseTypeDto>.SuccessAsync(_mapper.Map<BcmWcpMediaPressReleaseTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpMediaPressReleaseTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpMediaPressReleaseTypeRepository.GetById(Id);
            if (item == null) return Result<BcmWcpMediaPressReleaseTypeDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpMediaPressReleaseTypeRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpMediaPressReleaseTypeDto>.SuccessAsync(_mapper.Map<BcmWcpMediaPressReleaseTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpMediaPressReleaseTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

