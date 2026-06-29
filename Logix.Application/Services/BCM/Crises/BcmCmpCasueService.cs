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
    public class BcmCmpCasueService : GenericQueryService<BcmCmpCasue, BcmCmpCasueDto, BcmCmpBcmCmpCasueVw>, IBcmCmpCasueService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpCasueService(IQueryRepository<BcmCmpCasue> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCmpCasueAddDto>> Add(BcmCmpCasueAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCasueAddDto>.FailAsync($"faild Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpCasue>(entity);
                item.CreatedOn = DateTime.Now;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpCasueRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCasueAddDto>(don);

                return await Result<BcmCmpCasueAddDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpCasueAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmCmpCasueRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;
                _repositoryManager.BcmCmpCasueRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCasueDto>(item);
                return await Result<BcmCmpCasueDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpCasueDto>(item);
            return await Result<BcmCmpCasueDto?>.FailAsync($"faild delet , massge: {items}");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCasueEditDto>> Update(BcmCmpCasueEditDto entity, CancellationToken cancellationToken = default)
        {

            if (entity == null) return await Result<BcmCmpCasueEditDto>.FailAsync("fail update");

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpCasueRepository.GetById(id);
                if (item == null) return await Result<BcmCmpCasueEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpCasueRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCasueEditDto>(item);
                return await Result<BcmCmpCasueEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCasueEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
