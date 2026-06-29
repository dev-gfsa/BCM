using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.COP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.COP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.OCP;

namespace Logix.Application.Services.BCM.COP
{
    public class BcmCopServiceProviderAssessmentChecklistService : GenericQueryService<BcmCopServiceProviderAssessmentChecklist, BcmCopServiceProviderAssessmentChecklistDto, BcmCopServiceProviderAssessmentChecklistVw>, IBcmCopServiceProviderAssessmentChecklistService
    {


        private readonly ICopRepositoryManager copManagerRepository;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmCopServiceProviderAssessmentChecklistService(IQueryRepository<BcmCopServiceProviderAssessmentChecklist> queryRepository, ICopRepositoryManager copManagerRepository, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.copManagerRepository = copManagerRepository;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmCopServiceProviderAssessmentChecklistDto>> Add(BcmCopServiceProviderAssessmentChecklistDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCopServiceProviderAssessmentChecklistDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmCopServiceProviderAssessmentChecklist>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;


                var newEntity = await copManagerRepository.BcmCopServiceProviderAssessmentChecklistRepository.AddAndReturn(item);

                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCopServiceProviderAssessmentChecklistDto>(newEntity);


                return await Result<BcmCopServiceProviderAssessmentChecklistDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmCopServiceProviderAssessmentChecklistDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await copManagerRepository.BcmCopServiceProviderAssessmentChecklistRepository.GetById(Id);
                if (item == null) return Result<BcmCopServiceProviderAssessmentChecklistDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                copManagerRepository.BcmCopServiceProviderAssessmentChecklistRepository.Update(item);
                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCopServiceProviderAssessmentChecklistDto>.SuccessAsync(_mapper.Map<BcmCopServiceProviderAssessmentChecklistDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCopServiceProviderAssessmentChecklistDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await copManagerRepository.BcmCopServiceProviderAssessmentChecklistRepository.GetById(Id);
                if (item == null) return Result<BcmCopServiceProviderAssessmentChecklistDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                copManagerRepository.BcmCopServiceProviderAssessmentChecklistRepository.Update(item);
                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCopServiceProviderAssessmentChecklistDto>.SuccessAsync(_mapper.Map<BcmCopServiceProviderAssessmentChecklistDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCopServiceProviderAssessmentChecklistDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmCopServiceProviderAssessmentChecklistEditDto>> Update(BcmCopServiceProviderAssessmentChecklistEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCopServiceProviderAssessmentChecklistEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await copManagerRepository.BcmCopServiceProviderAssessmentChecklistRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmCopServiceProviderAssessmentChecklistEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                copManagerRepository.BcmCopServiceProviderAssessmentChecklistRepository.Update(item);
                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCopServiceProviderAssessmentChecklistEditDto>.SuccessAsync(_mapper.Map<BcmCopServiceProviderAssessmentChecklistEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCopServiceProviderAssessmentChecklistEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
