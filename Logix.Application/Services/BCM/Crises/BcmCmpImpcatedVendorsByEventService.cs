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
    public class BcmCmpImpcatedVendorsByEventService : GenericQueryService<BcmCmpImpcatedVendorsByEvent, BcmCmpImpcatedVendorsByEventDto, BcmCmpImpcatedVendorsByEventVw>, IBcmCmpImpcatedVendorsByEventService

    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpImpcatedVendorsByEventService(IQueryRepository<BcmCmpImpcatedVendorsByEvent> queryRepository, IMapper mapper, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpImpcatedVendorsByEventAddDto>> Add(BcmCmpImpcatedVendorsByEventAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpImpcatedVendorsByEventAddDto>.FailAsync("not found data");

            try
            {
                var item = _mapper.Map<BcmCmpImpcatedVendorsByEvent>(entity);
                item.CreatedOn = DateTime.Now;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpImpcatedVendorsByEventRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpImpcatedVendorsByEventAddDto>(don);

                return await Result<BcmCmpImpcatedVendorsByEventAddDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpImpcatedVendorsByEventAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmCmpImpcatedVendorsByEventRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;
                _repositoryManager.BcmCmpImpcatedVendorsByEventRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpImpcatedVendorsByEventDto>(item);
                return await Result<BcmCmpImpcatedVendorsByEventDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpImpcatedVendorsByEventDto>(item);
            return await Result<BcmCmpImpcatedVendorsByEventDto?>.FailAsync($"faild delet , massge: {items}");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpImpcatedVendorsByEventEditDto>> Update(BcmCmpImpcatedVendorsByEventEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpImpcatedVendorsByEventEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpImpcatedVendorsByEventRepository.GetById(id);
                if (item == null) return await Result<BcmCmpImpcatedVendorsByEventEditDto>.FailAsync($"Id {entity.Id}");

                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;

                _repositoryManager.BcmCmpImpcatedVendorsByEventRepository.Update(item);

                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var resit = _mapper.Map<BcmCmpImpcatedVendorsByEventEditDto>(item);
                return await Result<BcmCmpImpcatedVendorsByEventEditDto>.SuccessAsync(resit);

            }
            catch (Exception exc)
            {
                return await Result<BcmCmpImpcatedVendorsByEventEditDto>.FailAsync($"{exc.Message} ");
            }
        }
    }
}
