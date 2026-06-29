using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Services.BCM.Crises
{
    internal class BcmCmpWarningandCommunicatioPlanService : GenericQueryService<BcmCmpWarningandCommunicatioPlan, BcmCmpWarningandCommunicatioPlanDto, BcmCmpWarningandCommunicatioPlanVw>, IBcmCmpWarningandCommunicatioPlanService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpWarningandCommunicatioPlanService(IQueryRepository<BcmCmpWarningandCommunicatioPlan> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpWarningandCommunicatioPlanAddDto>> Add(BcmCmpWarningandCommunicatioPlanAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpWarningandCommunicatioPlanAddDto>.FailAsync($"failed add ,{GetType()},the passed entity is NULL !!!.");
            try
            {


                var map = _mapper.Map<BcmCmpWarningandCommunicatioPlan>(entity);
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;
                map.IsDeleted = false;
                var item = await _repositoryManager.BcmCmpWarningandCommunicatioPlanRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                if (item == null) return await Result<BcmCmpWarningandCommunicatioPlanAddDto>.FailAsync($"failure Add ");

                var NewMap = _mapper.Map<BcmCmpWarningandCommunicatioPlanAddDto>(item);
                return await Result<BcmCmpWarningandCommunicatioPlanAddDto>.SuccessAsync(NewMap);

            }
            catch (Exception ex)
            {
                return await Result<BcmCmpWarningandCommunicatioPlanAddDto>.FailAsync($"Exception in add ,{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {

            if (Id <= 0) return await Result.FailAsync($"not pass ID,{Id}");

            try
            {
                var item = await _repositoryManager.BcmCmpWarningandCommunicatioPlanRepository.GetById(Id);
                if (item == null) return await Result.FailAsync($"There is no item that has this identifier ,{Id} ");
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;
                item.IsDeleted = true;
                _repositoryManager.BcmCmpWarningandCommunicatioPlanRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var MapResult = _mapper.Map<BcmCmpWarningandCommunicatioPlanDto>(item);
                return await Result<BcmCmpWarningandCommunicatioPlanDto>.SuccessAsync($"succeeded Deleted {MapResult}");

            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync($"Exception Remove ==== {ex.Message} =====");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpWarningandCommunicatioPlanEditDto>> Update(BcmCmpWarningandCommunicatioPlanEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpWarningandCommunicatioPlanEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");



            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpWarningandCommunicatioPlanRepository.GetById(id);
                if (item == null) return await Result<BcmCmpWarningandCommunicatioPlanEditDto>.FailAsync($"identifier Edi{item}");

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;
                _repositoryManager.BcmCmpWarningandCommunicatioPlanRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var NewMap = _mapper.Map<BcmCmpWarningandCommunicatioPlanEditDto>(item);
                return await Result<BcmCmpWarningandCommunicatioPlanEditDto>.SuccessAsync(NewMap);



            }
            catch (Exception ex)
            {
                return await Result<BcmCmpWarningandCommunicatioPlanEditDto>.FailAsync($"Exception Edi ==== {ex.Message} =====");
            }
        }
    }
}
