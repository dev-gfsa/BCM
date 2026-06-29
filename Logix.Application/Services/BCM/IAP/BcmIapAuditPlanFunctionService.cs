using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.IAP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.IAP;

namespace Logix.Application.Services.BCM.IAP
{
    public class BcmIapAuditPlanFunctionService : GenericQueryService<BcmIapAuditPlanFunction, BcmIapAuditPlanFunctionDto, BcmIapAuditPlanFunctionVw>, IBcmIapAuditPlanFunctionService
    {


        private readonly IBcmIAPRepositoryManager bcmiapRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmIapAuditPlanFunctionService(IQueryRepository<BcmIapAuditPlanFunction> queryRepository, IBcmIAPRepositoryManager bcmiapRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmiapRepositoryManager = bcmiapRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmIapAuditPlanFunctionDto>> Add(BcmIapAuditPlanFunctionDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapAuditPlanFunctionDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmIapAuditPlanFunction>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmiapRepositoryManager.BcmIapAuditPlanFunctionRepository.AddAndReturn(item);

                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmIapAuditPlanFunctionDto>(newEntity);


                return await Result<BcmIapAuditPlanFunctionDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmIapAuditPlanFunctionDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmiapRepositoryManager.BcmIapAuditPlanFunctionRepository.GetById(Id);
                if (item == null) return Result<BcmIapAuditPlanFunctionDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmiapRepositoryManager.BcmIapAuditPlanFunctionRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapAuditPlanFunctionDto>.SuccessAsync(_mapper.Map<BcmIapAuditPlanFunctionDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapAuditPlanFunctionDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmiapRepositoryManager.BcmIapAuditPlanFunctionRepository.GetById(Id);
                if (item == null) return Result<BcmIapAuditPlanFunctionDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmiapRepositoryManager.BcmIapAuditPlanFunctionRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapAuditPlanFunctionDto>.SuccessAsync(_mapper.Map<BcmIapAuditPlanFunctionDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapAuditPlanFunctionDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmIapAuditPlanFunctionEditDto>> Update(BcmIapAuditPlanFunctionEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapAuditPlanFunctionEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmiapRepositoryManager.BcmIapAuditPlanFunctionRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmIapAuditPlanFunctionEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmiapRepositoryManager.BcmIapAuditPlanFunctionRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapAuditPlanFunctionEditDto>.SuccessAsync(_mapper.Map<BcmIapAuditPlanFunctionEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmIapAuditPlanFunctionEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
