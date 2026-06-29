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
    public class BcmRiskMatrixService : GenericQueryService<BcmRiskMatrix, BcmRiskMatrixDto, BcmRiskMatrixVw>, IBcmRiskMatrixService
    {


        private readonly IBcmRiskRepositoryManager bcmRiskRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmRiskMatrixService(IQueryRepository<BcmRiskMatrix> queryRepository, IBcmRiskRepositoryManager bcmRiskRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmRiskRepositoryManager = bcmRiskRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmRiskMatrixDto>> Add(BcmRiskMatrixDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRiskMatrixDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmRiskMatrix>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmRiskRepositoryManager.BcmRiskMatrixRepository.AddAndReturn(item);

                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmRiskMatrixDto>(newEntity);


                return await Result<BcmRiskMatrixDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmRiskMatrixDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskMatrixRepository.GetById(Id);
                if (item == null) return Result<BcmRiskMatrixDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmRiskRepositoryManager.BcmRiskMatrixRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskMatrixDto>.SuccessAsync(_mapper.Map<BcmRiskMatrixDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRiskMatrixDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskMatrixRepository.GetById(Id);
                if (item == null) return Result<BcmRiskMatrixDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmRiskRepositoryManager.BcmRiskMatrixRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskMatrixDto>.SuccessAsync(_mapper.Map<BcmRiskMatrixDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRiskMatrixDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmRiskMatrixEditDto>> Update(BcmRiskMatrixEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRiskMatrixEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskMatrixRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmRiskMatrixEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmRiskRepositoryManager.BcmRiskMatrixRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskMatrixEditDto>.SuccessAsync(_mapper.Map<BcmRiskMatrixEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmRiskMatrixEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
        public async Task<IResult<IEnumerable<dynamic>>> GetRiskAssessmentMatrixAfter()
        {
            var items = await bcmRiskRepositoryManager.BcmRiskMatrixRepository.GetRiskAssessmentMatrixAfter();
            if (items == null) return await Result<IEnumerable<dynamic>>.FailAsync("No data Found");
            return await Result<IEnumerable<dynamic>>.SuccessAsync(items, "report  records retrieved");
        }

        public async Task<IResult<IEnumerable<dynamic>>> GetRiskRiskSummery()
        {
            var items = await bcmRiskRepositoryManager.BcmRiskMatrixRepository.GetRiskRiskSummery();
            if (items == null) return await Result<IEnumerable<dynamic>>.FailAsync("No data Found");
            return await Result<IEnumerable<dynamic>>.SuccessAsync(items, "report  records retrieved");
        }

    }
}
