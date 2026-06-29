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
    public class BcmIapAuditScheduleDateService : GenericQueryService<BcmIapAuditScheduleDate, BcmIapAuditScheduleDateDto, BcmIapAuditScheduleDate>, IBcmIapAuditScheduleDateService
    {


        private readonly IBcmIAPRepositoryManager bcmiapRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmIapAuditScheduleDateService(IQueryRepository<BcmIapAuditScheduleDate> queryRepository, IBcmIAPRepositoryManager bcmiapRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmiapRepositoryManager = bcmiapRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmIapAuditScheduleDateDto>> Add(BcmIapAuditScheduleDateDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapAuditScheduleDateDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmIapAuditScheduleDate>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmiapRepositoryManager.BcmIapAuditScheduleDateRepository.AddAndReturn(item);

                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmIapAuditScheduleDateDto>(newEntity);


                return await Result<BcmIapAuditScheduleDateDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmIapAuditScheduleDateDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmiapRepositoryManager.BcmIapAuditScheduleDateRepository.GetById(Id);
                if (item == null) return Result<BcmIapAuditScheduleDateDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmiapRepositoryManager.BcmIapAuditScheduleDateRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapAuditScheduleDateDto>.SuccessAsync(_mapper.Map<BcmIapAuditScheduleDateDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapAuditScheduleDateDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmiapRepositoryManager.BcmIapAuditScheduleDateRepository.GetById(Id);
                if (item == null) return Result<BcmIapAuditScheduleDateDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmiapRepositoryManager.BcmIapAuditScheduleDateRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapAuditScheduleDateDto>.SuccessAsync(_mapper.Map<BcmIapAuditScheduleDateDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapAuditScheduleDateDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmIapAuditScheduleDateEditDto>> Update(BcmIapAuditScheduleDateEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapAuditScheduleDateEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmiapRepositoryManager.BcmIapAuditScheduleDateRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmIapAuditScheduleDateEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmiapRepositoryManager.BcmIapAuditScheduleDateRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapAuditScheduleDateEditDto>.SuccessAsync(_mapper.Map<BcmIapAuditScheduleDateEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmIapAuditScheduleDateEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}
