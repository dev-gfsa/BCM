using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Services.BCM.Crises
{
    public  class BcmCmpRelatedCrisesResponsePlanService :GenericQueryService<BcmCmpRelatedCrisesResponsePlan, BcmCmpRelatedCrisesResponsePlanDto, BcmCmpRelatedCrisesResponsePlanVw>,IBcmCmpRelatedCrisesResponsePlanService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpRelatedCrisesResponsePlanService(IQueryRepository<BcmCmpRelatedCrisesResponsePlan> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper,ISessionHelper session) : base(queryRepository, mapper)
        {
            this._mapper = mapper;
            this.session = session;
            this._repositoryManager=bCMCrisesRepositoryManager;
        }

        public async Task<IResult<BcmCmpRelatedCrisesResponsePlanAddDto>> Add(BcmCmpRelatedCrisesResponsePlanAddDto entity, CancellationToken cancellationToken = default)
        {

            if (entity == null) return await Result<BcmCmpRelatedCrisesResponsePlanAddDto>.FailAsync($"failed Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpRelatedCrisesResponsePlan>(entity);
                item.CreatedOn = DateTime.UtcNow;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpRelatedCrisesResponsePlanRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpRelatedCrisesResponsePlanAddDto>(don);

                return await Result<BcmCmpRelatedCrisesResponsePlanAddDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpRelatedCrisesResponsePlanAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmCmpRelatedCrisesResponsePlanRepository.GetById(Id);
                if (item != null)
                {
                    item.IsDeleted = true;
                    _repositoryManager.BcmCmpRelatedCrisesResponsePlanRepository.Update(item);
                    await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    var result = _mapper.Map<BcmCmpRelatedCrisesResponsePlanDto>(item);
                    return await Result<BcmCmpRelatedCrisesResponsePlanDto>.SuccessAsync(result);
                }
                var items = _mapper.Map<BcmCmpRelatedCrisesResponsePlanDto>(item);
                return await Result<Result>.FailAsync($"Fail  DELETED");
            }
            catch (Exception exc)
            {
                return await Result<Result<object>>.FailAsync($"Fail Exception {exc.Message}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpRelatedCrisesResponsePlanEditDto>> Update(BcmCmpRelatedCrisesResponsePlanEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpRelatedCrisesResponsePlanEditDto>.FailAsync("fail update");

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpRelatedCrisesResponsePlanRepository.GetById(id);
                if (item == null) return await Result<BcmCmpRelatedCrisesResponsePlanEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpRelatedCrisesResponsePlanRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpRelatedCrisesResponsePlanEditDto>(item);
                return await Result<BcmCmpRelatedCrisesResponsePlanEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpRelatedCrisesResponsePlanEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
