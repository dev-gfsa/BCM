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
    public class BcmWcpExternalStakeholdersCommDuringCrisesService : GenericQueryService<BcmWcpExternalStakeholdersCommDuringCrises, BcmWcpExternalStakeholdersCommDuringCrisesDto, BcmWcpExternalStakeholdersCommDuringCrisesVw>, IBcmWcpExternalStakeholdersCommDuringCrisesService //BcmWcpExternalStakeholdersCommDuringCrises 
    {
        private readonly IBCMWCPRepositoryManager _bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmWcpExternalStakeholdersCommDuringCrisesService(IQueryRepository<BcmWcpExternalStakeholdersCommDuringCrises> queryRepository, IBCMWCPRepositoryManager wcpRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmWCPRepositoryManager = wcpRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmWcpExternalStakeholdersCommDuringCrisesDto>> Add(BcmWcpExternalStakeholdersCommDuringCrisesDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpExternalStakeholdersCommDuringCrisesDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmWcpExternalStakeholdersCommDuringCrises>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommDuringCrisesRepository.AddAndReturn(item);

                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpExternalStakeholdersCommDuringCrisesDto>(newEntity);


                return await Result<BcmWcpExternalStakeholdersCommDuringCrisesDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpExternalStakeholdersCommDuringCrisesDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmWcpExternalStakeholdersCommDuringCrisesEditDto>> Update(BcmWcpExternalStakeholdersCommDuringCrisesEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpExternalStakeholdersCommDuringCrisesEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommDuringCrisesRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmWcpExternalStakeholdersCommDuringCrisesEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommDuringCrisesRepository.Update(item);

            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpExternalStakeholdersCommDuringCrisesEditDto>.SuccessAsync(_mapper.Map<BcmWcpExternalStakeholdersCommDuringCrisesEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpExternalStakeholdersCommDuringCrisesEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommDuringCrisesRepository.GetById(Id);
            if (item == null) return Result<BcmWcpExternalStakeholdersCommDuringCrisesDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommDuringCrisesRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpExternalStakeholdersCommDuringCrisesDto>.SuccessAsync(_mapper.Map<BcmWcpExternalStakeholdersCommDuringCrisesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpExternalStakeholdersCommDuringCrisesDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommDuringCrisesRepository.GetById(Id);
            if (item == null) return Result<BcmWcpExternalStakeholdersCommDuringCrisesDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommDuringCrisesRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpExternalStakeholdersCommDuringCrisesDto>.SuccessAsync(_mapper.Map<BcmWcpExternalStakeholdersCommDuringCrisesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpExternalStakeholdersCommDuringCrisesDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

