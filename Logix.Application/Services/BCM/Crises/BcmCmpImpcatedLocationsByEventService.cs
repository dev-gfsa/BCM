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
    public class BcmCmpImpcatedLocationsByEventService : GenericQueryService<BcmCmpImpcatedLocationsByEvent, BcmCmpImpcatedLocationsByEventDto, BcmCmpImpcatedLocationsByEventVw>, IBcmCmpImpcatedLocationsByEventService

    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpImpcatedLocationsByEventService(IQueryRepository<BcmCmpImpcatedLocationsByEvent> queryRepository, IMapper mapper, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }


        public async Task<IResult<BcmCmpImpcatedLocationsByEventAddDto>> Add(BcmCmpImpcatedLocationsByEventAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpImpcatedLocationsByEventAddDto>.FailAsync($"faild Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpImpcatedLocationsByEvent>(entity);
                item.IsDeleted = false;
                var result = await _repositoryManager.BcmCmpImpcatedLocationsByEventRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var tem = _mapper.Map<BcmCmpImpcatedLocationsByEventAddDto>(item);

                return await Result<BcmCmpImpcatedLocationsByEventAddDto>.SuccessAsync(tem);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpImpcatedLocationsByEventAddDto>.FailAsync($"failed Add,{ex}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {


                if (Id <= 0) return await Result.FailAsync($"failed,{Id}");

                var item = await _repositoryManager.BcmCmpImpcatedLocationsByEventRepository.GetById(Id);
                if (item == null) return await Result<IResult>.FailAsync($"failed delete ,{Id}");

                item.IsDeleted = true;
                _repositoryManager.BcmCmpImpcatedLocationsByEventRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync("Success");
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpImpcatedLocationsByEventDto>.FailAsync($"Exception {ex.Message}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpImpcatedLocationsByEventEditDto>> Update(BcmCmpImpcatedLocationsByEventEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpImpcatedLocationsByEventEditDto>.FailAsync($"failed, {entity}");
            try
            {
                var item = await _repositoryManager.BcmCmpImpcatedLocationsByEventRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmCmpImpcatedLocationsByEventEditDto>.FailAsync($" failed update,{entity}");
                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmCmpImpcatedLocationsByEventRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpImpcatedLocationsByEventEditDto>(item);
                return await Result<BcmCmpImpcatedLocationsByEventEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpImpcatedLocationsByEventEditDto>.FailAsync($"failed update,{ex}");
            }
        }
    }


}
