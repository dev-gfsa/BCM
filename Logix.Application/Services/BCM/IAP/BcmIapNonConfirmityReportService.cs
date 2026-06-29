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
    public class BcmIapNonConfirmityReportService : GenericQueryService<BcmIapNonConfirmityReport, BcmIapNonConfirmityReportDto, BcmIapNonConfirmityReportVw>, IBcmIapNonConfirmityReportService
    {


        private readonly IBcmIAPRepositoryManager apRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmIapNonConfirmityReportService(IQueryRepository<BcmIapNonConfirmityReport> queryRepository, IBcmIAPRepositoryManager apRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.apRepositoryManager = apRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmIapNonConfirmityReportDto>> Add(BcmIapNonConfirmityReportDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapNonConfirmityReportDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmIapNonConfirmityReport>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await apRepositoryManager.BcmIapNonConfirmityReportRepository.AddAndReturn(item);

                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmIapNonConfirmityReportDto>(newEntity);


                return await Result<BcmIapNonConfirmityReportDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmIapNonConfirmityReportDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await apRepositoryManager.BcmIapNonConfirmityReportRepository.GetById(Id);
                if (item == null) return Result<BcmIapNonConfirmityReportDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                apRepositoryManager.BcmIapNonConfirmityReportRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityReportDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityReportDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapNonConfirmityReportDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await apRepositoryManager.BcmIapNonConfirmityReportRepository.GetById(Id);
                if (item == null) return Result<BcmIapNonConfirmityReportDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                apRepositoryManager.BcmIapNonConfirmityReportRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityReportDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityReportDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapNonConfirmityReportDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmIapNonConfirmityReportEditDto>> Update(BcmIapNonConfirmityReportEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapNonConfirmityReportEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await apRepositoryManager.BcmIapNonConfirmityReportRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmIapNonConfirmityReportEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                apRepositoryManager.BcmIapNonConfirmityReportRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityReportEditDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityReportEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmIapNonConfirmityReportEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}
