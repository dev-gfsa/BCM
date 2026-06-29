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
    public class BcmRiskContextCategoryService : GenericQueryService<BcmRiskContextCategory, BcmRiskContextCategoryDto, BcmRiskContextCategory>, IBcmRiskContextCategoryService
    {


        private readonly IBcmRiskRepositoryManager bcmRiskRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmRiskContextCategoryService(IQueryRepository<BcmRiskContextCategory> queryRepository, IBcmRiskRepositoryManager bcmRiskRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmRiskRepositoryManager = bcmRiskRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmRiskContextCategoryDto>> Add(BcmRiskContextCategoryDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRiskContextCategoryDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmRiskContextCategory>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmRiskRepositoryManager.BcmRiskContextCategoryRepository.AddAndReturn(item);

                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmRiskContextCategoryDto>(newEntity);


                return await Result<BcmRiskContextCategoryDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmRiskContextCategoryDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskContextCategoryRepository.GetById(Id);
                if (item == null) return Result<BcmRiskContextCategoryDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmRiskRepositoryManager.BcmRiskContextCategoryRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskContextCategoryDto>.SuccessAsync(_mapper.Map<BcmRiskContextCategoryDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRiskContextCategoryDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskContextCategoryRepository.GetById(Id);
                if (item == null) return Result<BcmRiskDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmRiskRepositoryManager.BcmRiskContextCategoryRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskContextCategoryDto>.SuccessAsync(_mapper.Map<BcmRiskContextCategoryDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRiskContextCategoryDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmRiskContextCategoryEditDto>> Update(BcmRiskContextCategoryEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRiskContextCategoryEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskContextCategoryRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmRiskContextCategoryEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmRiskRepositoryManager.BcmRiskContextCategoryRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskContextCategoryEditDto>.SuccessAsync(_mapper.Map<BcmRiskContextCategoryEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmRiskContextCategoryEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
