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
    public class BcmWcpInformationTypeService : GenericQueryService<BcmWcpInformationType, BcmWcpInformationTypeDto, BcmWcpInformationType>, IBcmWcpInformationTypeService //BcmWcpInformationType 
    {
        private readonly IBCMWCPRepositoryManager _bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmWcpInformationTypeService(IQueryRepository<BcmWcpInformationType> queryRepository, IBCMWCPRepositoryManager wcpRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmWCPRepositoryManager = wcpRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmWcpInformationTypeAddDto>> Add(BcmWcpInformationTypeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpInformationTypeAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmWcpInformationType>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmWCPRepositoryManager.BcmWcpInformationTypeRepository.AddAndReturn(item);

                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpInformationTypeAddDto>(newEntity);


                return await Result<BcmWcpInformationTypeAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpInformationTypeAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmWcpInformationTypeEditDto>> Update(BcmWcpInformationTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpInformationTypeEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmWCPRepositoryManager.BcmWcpInformationTypeRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmWcpInformationTypeEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmWCPRepositoryManager.BcmWcpInformationTypeRepository.Update(item);

            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpInformationTypeEditDto>.SuccessAsync(_mapper.Map<BcmWcpInformationTypeEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpInformationTypeEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpInformationTypeRepository.GetById(Id);
            if (item == null) return Result<BcmWcpInformationTypeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpInformationTypeRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpInformationTypeDto>.SuccessAsync(_mapper.Map<BcmWcpInformationTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpInformationTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpInformationTypeRepository.GetById(Id);
            if (item == null) return Result<BcmWcpInformationTypeDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpInformationTypeRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpInformationTypeDto>.SuccessAsync(_mapper.Map<BcmWcpInformationTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpInformationTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

