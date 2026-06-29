using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.ITDRP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Services.BCM.ITDRP
{
    public class BcmItdrpTestPlanScheduleService : GenericQueryService<BcmItdrpTestPlanSchedule, BcmItdrpTestPlanScheduleDto, BcmItdrTestPlanScheduleVw>, IBcmItdrpTestPlanScheduleService
    {


        private readonly IBCMItdrpRepositoryManager bcmitdrpRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmItdrpTestPlanScheduleService(IQueryRepository<BcmItdrpTestPlanSchedule> queryRepository, IBCMItdrpRepositoryManager bcmitdrpRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmitdrpRepositoryManager = bcmitdrpRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmItdrpTestPlanScheduleDto>> Add(BcmItdrpTestPlanScheduleDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmItdrpTestPlanScheduleDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmItdrpTestPlanSchedule>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmitdrpRepositoryManager.BcmItdrpTestPlanScheduleRepository.AddAndReturn(item);

                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmItdrpTestPlanScheduleDto>(newEntity);


                return await Result<BcmItdrpTestPlanScheduleDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmItdrpTestPlanScheduleDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmitdrpRepositoryManager.BcmItdrpTestPlanScheduleRepository.GetById(Id);
                if (item == null) return Result<BcmItdrpTestPlanScheduleDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmitdrpRepositoryManager.BcmItdrpTestPlanScheduleRepository.Update(item);
                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmItdrpTestPlanScheduleDto>.SuccessAsync(_mapper.Map<BcmItdrpTestPlanScheduleDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmItdrpTestPlanScheduleDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmItdrpTestPlanScheduleEditDto>> Update(BcmItdrpTestPlanScheduleEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmItdrpTestPlanScheduleEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmitdrpRepositoryManager.BcmItdrpTestPlanScheduleRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmItdrpTestPlanScheduleEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmitdrpRepositoryManager.BcmItdrpTestPlanScheduleRepository.Update(item);
                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmItdrpTestPlanScheduleEditDto>.SuccessAsync(_mapper.Map<BcmItdrpTestPlanScheduleEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmItdrpTestPlanScheduleEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
