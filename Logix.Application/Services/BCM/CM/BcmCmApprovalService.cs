using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.BCM.CM
{
    public class BcmCmApprovalService : GenericQueryService<BcmCmApproval, BcmCmApprovalDto, BcmCmApprovalVw>, IBcmCmApprovalService
    {
        private readonly IBCMChangeManagemntRepositoryManager _ChangeManagemntrepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService _localizationService;
        public BcmCmApprovalService(IQueryRepository<BcmCmApproval> queryRepository,
            IMapper mapper,
            IBCMChangeManagemntRepositoryManager RepositoryManager, ILocalizationService localizationService,
            ISessionHelper session) : base(queryRepository, mapper)
        {
            this._ChangeManagemntrepositoryManager = RepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this._localizationService = localizationService;
        }

        public async Task<IResult<BcmCmApprovalAddDto>> Add(BcmCmApprovalAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmApprovalAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmApproval>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
              
                item.IsDeleted = false;


                var newEntity = await _ChangeManagemntrepositoryManager.BcmCmApprovalRepository.AddAndReturn(item);

                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmApprovalAddDto>(newEntity);


                return await Result<BcmCmApprovalAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmApprovalAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _ChangeManagemntrepositoryManager.BcmCmApprovalRepository.GetById(Id);
            if (item == null) return Result<BcmCmApprovalDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _ChangeManagemntrepositoryManager.BcmCmApprovalRepository.Update(item);
            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmApprovalDto>.SuccessAsync(_mapper.Map<BcmCmApprovalDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCmApprovalDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public  Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmApprovalEditDto>> Update(BcmCmApprovalEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmApprovalEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _ChangeManagemntrepositoryManager.BcmCmApprovalRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCmApprovalEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;


            _mapper.Map(entity, item);

            _ChangeManagemntrepositoryManager.BcmCmApprovalRepository.Update(item);

            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmApprovalEditDto>.SuccessAsync(_mapper.Map<BcmCmApprovalEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCmApprovalEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
    }

