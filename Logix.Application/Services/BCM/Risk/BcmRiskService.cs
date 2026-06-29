using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Risk;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Services.BCM.Risk
{
    public class BcmRiskService : GenericQueryService<BcmRisk, BcmRiskDto, BcmRisksVw>, IBcmRiskService
    {


        private readonly IBcmRiskRepositoryManager bcmRiskRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmRiskService(IQueryRepository<BcmRisk> queryRepository, IBcmRiskRepositoryManager bcmRiskRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmRiskRepositoryManager = bcmRiskRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmRiskDto>> Add(BcmRiskDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRiskDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmRisk>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmRiskRepositoryManager.BcmRiskRepository.AddAndReturn(item);

                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmRiskDto>(newEntity);


                return await Result<BcmRiskDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmRiskDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskRepository.GetById(Id);
                if (item == null) return Result<BcmRiskDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmRiskRepositoryManager.BcmRiskRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskDto>.SuccessAsync(_mapper.Map<BcmRiskDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRiskDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskRepository.GetById(Id);
                if (item == null) return Result<BcmRiskDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmRiskRepositoryManager.BcmRiskRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskDto>.SuccessAsync(_mapper.Map<BcmRiskDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRiskDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmRiskEditDto>> Update(BcmRiskEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRiskEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmRiskEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmRiskRepositoryManager.BcmRiskRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskEditDto>.SuccessAsync(_mapper.Map<BcmRiskEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmRiskEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
        public async Task<IResult<IEnumerable<dynamic>>> GetRiskAssessmentMatrixInitial()
        {
            var items = await bcmRiskRepositoryManager.BcmRiskRepository.GetRiskAssessmentMatrixInitial();
            if (items == null) return await Result<IEnumerable<dynamic>>.FailAsync("No data Found");
            return await Result<IEnumerable<dynamic>>.SuccessAsync(items, "report  records retrieved");
        }
    }
}
