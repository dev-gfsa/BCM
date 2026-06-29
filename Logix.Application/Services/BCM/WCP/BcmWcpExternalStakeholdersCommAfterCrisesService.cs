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
    public class BcmWcpExternalStakeholdersCommAfterCrisesService : GenericQueryService<BcmWcpExternalStakeholdersCommAfterCrises, BcmWcpExternalStakeholdersCommAfterCrisesDto, BcmWcpExternalStakeholdersCommAfterCrisesVw>, IBcmWcpExternalStakeholdersCommAfterCrisesService //BcmWcpExternalStakeholdersCommAfterCrises 
    {
        private readonly IBCMWCPRepositoryManager _bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmWcpExternalStakeholdersCommAfterCrisesService(IQueryRepository<BcmWcpExternalStakeholdersCommAfterCrises> queryRepository, IBCMWCPRepositoryManager wcpRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmWCPRepositoryManager = wcpRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmWcpExternalStakeholdersCommAfterCrisesAddDto>> Add(BcmWcpExternalStakeholdersCommAfterCrisesAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpExternalStakeholdersCommAfterCrisesAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmWcpExternalStakeholdersCommAfterCrises>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommAfterCrisesRepository.AddAndReturn(item);

                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpExternalStakeholdersCommAfterCrisesAddDto>(newEntity);


                return await Result<BcmWcpExternalStakeholdersCommAfterCrisesAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpExternalStakeholdersCommAfterCrisesAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmWcpExternalStakeholdersCommAfterCrisesEditDto>> Update(BcmWcpExternalStakeholdersCommAfterCrisesEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpExternalStakeholdersCommAfterCrisesEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommAfterCrisesRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmWcpExternalStakeholdersCommAfterCrisesEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommAfterCrisesRepository.Update(item);

            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpExternalStakeholdersCommAfterCrisesEditDto>.SuccessAsync(_mapper.Map<BcmWcpExternalStakeholdersCommAfterCrisesEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpExternalStakeholdersCommAfterCrisesEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommAfterCrisesRepository.GetById(Id);
            if (item == null) return Result<BcmWcpExternalStakeholdersCommAfterCrisesDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommAfterCrisesRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpExternalStakeholdersCommAfterCrisesDto>.SuccessAsync(_mapper.Map<BcmWcpExternalStakeholdersCommAfterCrisesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpExternalStakeholdersCommAfterCrisesDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommAfterCrisesRepository.GetById(Id);
            if (item == null) return Result<BcmWcpExternalStakeholdersCommAfterCrisesDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpExternalStakeholdersCommAfterCrisesRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpExternalStakeholdersCommAfterCrisesDto>.SuccessAsync(_mapper.Map<BcmWcpExternalStakeholdersCommAfterCrisesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpExternalStakeholdersCommAfterCrisesDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

