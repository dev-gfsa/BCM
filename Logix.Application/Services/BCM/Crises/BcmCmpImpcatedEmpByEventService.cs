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
    public class BcmCmpImpcatedEmpByEventService : GenericQueryService<BcmCmpImpcatedEmpByEvent, BcmCmpImpcatedEmpByEventDto, BcmCmpImpcatedEmpByEventVw>, IBcmCmpImpcatedEmpByEventService

    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpImpcatedEmpByEventService(IQueryRepository<BcmCmpImpcatedEmpByEvent> queryRepository, IMapper mapper, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpImpcatedEmpByEventAddDto>> Add(BcmCmpImpcatedEmpByEventAddDto entity, CancellationToken cancellationToken = default)
        {

            if (entity == null) return await Result<BcmCmpImpcatedEmpByEventAddDto>.FailAsync($"faild Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpImpcatedEmpByEvent>(entity);
                item.IsDeleted = false;
                item.CreatedOn = DateTime.UtcNow;
                item.CreatedBy = session.UserId;
                var result = await _repositoryManager.BcmCmpImpcatedEmpByEventRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var tem = _mapper.Map<BcmCmpImpcatedEmpByEventAddDto>(item);

                return await Result<BcmCmpImpcatedEmpByEventAddDto>.SuccessAsync(tem);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpImpcatedEmpByEventAddDto>.FailAsync($"faild Add,{ex}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {

            if (Id <= 0) return await Result.FailAsync($"faild,{Id}");

            var item = await _repositoryManager.BcmCmpImpcatedEmpByEventRepository.GetById(Id);
            if (item == null) return await Result<IResult>.FailAsync($"faild delet ,{Id}");

            item.IsDeleted = true;
            _repositoryManager.BcmCmpImpcatedEmpByEventRepository.Update(item);
            await _repositoryManager.UnitOfWork.CompleteAsync();
            return await Result<IResult>.SuccessAsync("Success");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpImpcatedEmpByEventEditDto>> Update(BcmCmpImpcatedEmpByEventEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpImpcatedEmpByEventEditDto>.FailAsync($"failed, {entity}");
            try
            {
                var item = await _repositoryManager.BcmCmpImpcatedEmpByEventRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmCmpImpcatedEmpByEventEditDto>.FailAsync($" failed update,{entity}");
                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpImpcatedEmpByEventRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpImpcatedEmpByEventEditDto>(item);
                return await Result<BcmCmpImpcatedEmpByEventEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpImpcatedEmpByEventEditDto>.FailAsync($"failde update,{ex}");
            }
        }


    }
}
