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
    public class BcmItdrpPeriodicRecoverTestService : GenericQueryService<BcmItdrpPeriodicRecoverTest, BcmItdrpPeriodicRecoverTestDto, BcmItdrPeriodicRecoverTestsVw>, IBcmItdrpPeriodicRecoverTestService
    {


        private readonly IBCMItdrpRepositoryManager bcmitdrpRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmItdrpPeriodicRecoverTestService(IQueryRepository<BcmItdrpPeriodicRecoverTest> queryRepository, IBCMItdrpRepositoryManager bcmitdrpRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmitdrpRepositoryManager = bcmitdrpRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmItdrpPeriodicRecoverTestDto>> Add(BcmItdrpPeriodicRecoverTestDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmItdrpPeriodicRecoverTestDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmItdrpPeriodicRecoverTest>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmitdrpRepositoryManager.BcmItdrpPeriodicRecoverTestRepository.AddAndReturn(item);

                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmItdrpPeriodicRecoverTestDto>(newEntity);


                return await Result<BcmItdrpPeriodicRecoverTestDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmItdrpPeriodicRecoverTestDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmitdrpRepositoryManager.BcmItdrpPeriodicRecoverTestRepository.GetById(Id);
                if (item == null) return Result<BcmItdrpPeriodicRecoverTestDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmitdrpRepositoryManager.BcmItdrpPeriodicRecoverTestRepository.Update(item);
                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmItdrpPeriodicRecoverTestDto>.SuccessAsync(_mapper.Map<BcmItdrpPeriodicRecoverTestDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmItdrpPeriodicRecoverTestDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmItdrpPeriodicRecoverTestEditDto>> Update(BcmItdrpPeriodicRecoverTestEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmItdrpPeriodicRecoverTestEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmitdrpRepositoryManager.BcmItdrpPeriodicRecoverTestRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmItdrpPeriodicRecoverTestEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmitdrpRepositoryManager.BcmItdrpPeriodicRecoverTestRepository.Update(item);
                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmItdrpPeriodicRecoverTestEditDto>.SuccessAsync(_mapper.Map<BcmItdrpPeriodicRecoverTestEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmItdrpPeriodicRecoverTestEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

