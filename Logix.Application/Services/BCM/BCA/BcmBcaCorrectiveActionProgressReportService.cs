using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.BCA;
using Logix.Application.Wrapper;
using Logix.Domain.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Services.BCA
{
    public class BcmBcaCorrectiveActionProgressReportService : GenericQueryService<BcmBcaCorrectiveActionProgressReport, BcmBcaCorrectiveActionProgressReportDto, BcmBcaCorrectiveActionProgressReportVw>, IBcmBcaCorrectiveActionProgressReportService
    {


        private readonly IBcaRepositoryManager bcaRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmBcaCorrectiveActionProgressReportService(IQueryRepository<BcmBcaCorrectiveActionProgressReport> queryRepository, IBcaRepositoryManager bcaRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcaRepositoryManager = bcaRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmBcaCorrectiveActionProgressReportDto>> Add(BcmBcaCorrectiveActionProgressReportDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaCorrectiveActionProgressReportDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmBcaCorrectiveActionProgressReport>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcaRepositoryManager.BcmBcaCorrectiveActionProgressReportRepository.AddAndReturn(item);

                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcaCorrectiveActionProgressReportDto>(newEntity);


                return await Result<BcmBcaCorrectiveActionProgressReportDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmBcaCorrectiveActionProgressReportDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionProgressReportRepository.GetById(Id);
                if (item == null) return Result<BcmBcaCorrectiveActionProgressReportDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaCorrectiveActionProgressReportRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionProgressReportDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionProgressReportDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaCorrectiveActionProgressReportDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionProgressReportRepository.GetById(Id);
                if (item == null) return Result<BcmBcaCorrectiveActionProgressReportDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaCorrectiveActionProgressReportRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionProgressReportDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionProgressReportDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaCorrectiveActionProgressReportDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmBcaCorrectiveActionProgressReportEditDto>> Update(BcmBcaCorrectiveActionProgressReportEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaCorrectiveActionProgressReportEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionProgressReportRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmBcaCorrectiveActionProgressReportEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcaRepositoryManager.BcmBcaCorrectiveActionProgressReportRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionProgressReportEditDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionProgressReportEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcaCorrectiveActionProgressReportEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
