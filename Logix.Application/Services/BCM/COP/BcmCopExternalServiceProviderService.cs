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
    public class BcmCopExternalServiceProviderService : GenericQueryService<BcmCopExternalServiceProvider, BcmCopExternalServiceProviderDto, BcmCopExternalServiceProvidersVw>, IBcmCopExternalServiceProviderService
    {


        private readonly ICopRepositoryManager copManagerRepository;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmCopExternalServiceProviderService(IQueryRepository<BcmCopExternalServiceProvider> queryRepository, ICopRepositoryManager copManagerRepository, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.copManagerRepository = copManagerRepository;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmCopExternalServiceProviderDto>> Add(BcmCopExternalServiceProviderDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCopExternalServiceProviderDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmCopExternalServiceProvider>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;


                var newEntity = await copManagerRepository.BcmCopExternalServiceProviderRepository.AddAndReturn(item);

                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCopExternalServiceProviderDto>(newEntity);


                return await Result<BcmCopExternalServiceProviderDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmCopExternalServiceProviderDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await copManagerRepository.BcmCopExternalServiceProviderRepository.GetById(Id);
                if (item == null) return Result<BcmCopExternalServiceProviderDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                copManagerRepository.BcmCopExternalServiceProviderRepository.Update(item);
                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCopExternalServiceProviderDto>.SuccessAsync(_mapper.Map<BcmCopExternalServiceProviderDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCopExternalServiceProviderDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await copManagerRepository.BcmCopExternalServiceProviderRepository.GetById(Id);
                if (item == null) return Result<BcmCopExternalServiceProviderDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                copManagerRepository.BcmCopExternalServiceProviderRepository.Update(item);
                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCopExternalServiceProviderDto>.SuccessAsync(_mapper.Map<BcmCopExternalServiceProviderDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCopExternalServiceProviderDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmCopExternalServiceProviderEditDto>> Update(BcmCopExternalServiceProviderEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCopExternalServiceProviderEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await copManagerRepository.BcmCopExternalServiceProviderRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmCopExternalServiceProviderEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                copManagerRepository.BcmCopExternalServiceProviderRepository.Update(item);
                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCopExternalServiceProviderEditDto>.SuccessAsync(_mapper.Map<BcmCopExternalServiceProviderEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCopExternalServiceProviderEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
