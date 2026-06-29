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
    public class BcmCmpImpcatedProcessesByEventService : GenericQueryService<BcmCmpImpcatedProcessesByEvent, BcmCmpImpcatedProcessesByEventDto, BcmCmpImpcatedProcessesByEventVw>, IBcmCmpImpcatedProcessesByEventService

    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpImpcatedProcessesByEventService(IQueryRepository<BcmCmpImpcatedProcessesByEvent> queryRepository, IMapper mapper, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpImpcatedProcessesByEventAddDto>> Add(BcmCmpImpcatedProcessesByEventAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpImpcatedProcessesByEventAddDto>.FailAsync($"faild add ,{entity}");
            try
            {
                var item = _mapper.Map<BcmCmpImpcatedProcessesByEvent>(entity);
                item.IsDeleted = false;
                item.CreatedBy = DateTime.UtcNow;
                item.CreatedOn = session.UserId;
                var reslt = await _repositoryManager.BcmCmpImpcatedProcessesByEventRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var result = _mapper.Map<BcmCmpImpcatedProcessesByEventAddDto>(reslt);

                return await Result<BcmCmpImpcatedProcessesByEventAddDto>.SuccessAsync(result);


            }
            catch (Exception ex)
            {
                return await Result<BcmCmpImpcatedProcessesByEventAddDto>.FailAsync(ex.ToString());
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {

            if (Id <= 0) return await Result.FailAsync($"faild,{Id}");

            var item = await _repositoryManager.BcmCmpImpcatedProcessesByEventRepository.GetById(Id);
            if (item == null) return await Result<IResult>.FailAsync($"faild delet ,{Id}");

            item.IsDeleted = true;
            _repositoryManager.BcmCmpImpcatedProcessesByEventRepository.Update(item);
            await _repositoryManager.UnitOfWork.CompleteAsync();
            return await Result<IResult>.SuccessAsync("Success");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpImpcatedProcessesByEventEditDto>> Update(BcmCmpImpcatedProcessesByEventEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpImpcatedProcessesByEventEditDto>.FailAsync($"failed, {entity}");
            try
            {
                var item = await _repositoryManager.BcmCmpImpcatedProcessesByEventRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmCmpImpcatedProcessesByEventEditDto>.FailAsync($" failed update,{entity}");
                _mapper.Map(entity, item);
                item.ModifiedBy = DateTime.UtcNow;
                item.ModifiedOn = session.UserId;
                _repositoryManager.BcmCmpImpcatedProcessesByEventRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpImpcatedProcessesByEventEditDto>(item);
                return await Result<BcmCmpImpcatedProcessesByEventEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpImpcatedProcessesByEventEditDto>.FailAsync($"failde update,{ex}");
            }
        }
    }
}
