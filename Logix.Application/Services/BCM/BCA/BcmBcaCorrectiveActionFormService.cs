using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.BCA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Services.BCA
{
    public class BcmBcaCorrectiveActionFormService : GenericQueryService<BcmBcaCorrectiveActionForm, BcmBcaCorrectiveActionFormDto, BcmBcaCorrectiveActionFormVw>, IBcmBcaCorrectiveActionFormService
    {


        private readonly IBcaRepositoryManager bcaRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmBcaCorrectiveActionFormService(IQueryRepository<BcmBcaCorrectiveActionForm> queryRepository, IBcaRepositoryManager bcaRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcaRepositoryManager = bcaRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmBcaCorrectiveActionFormDto>> Add(BcmBcaCorrectiveActionFormDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaCorrectiveActionFormDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmBcaCorrectiveActionForm>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcaRepositoryManager.BcmBcaCorrectiveActionFormRepository.AddAndReturn(item);

                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcaCorrectiveActionFormDto>(newEntity);


                return await Result<BcmBcaCorrectiveActionFormDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmBcaCorrectiveActionFormDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionFormRepository.GetById(Id);
                if (item == null) return Result<BcmBcaCorrectiveActionFormDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaCorrectiveActionFormRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionFormDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionFormDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaCorrectiveActionFormDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionFormRepository.GetById(Id);
                if (item == null) return Result<BcmBcaCorrectiveActionFormDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaCorrectiveActionFormRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionFormDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionFormDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaCorrectiveActionFormDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmBcaCorrectiveActionFormEditDto>> Update(BcmBcaCorrectiveActionFormEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaCorrectiveActionFormEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionFormRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmBcaCorrectiveActionFormEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcaRepositoryManager.BcmBcaCorrectiveActionFormRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionFormEditDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionFormEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcaCorrectiveActionFormEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}