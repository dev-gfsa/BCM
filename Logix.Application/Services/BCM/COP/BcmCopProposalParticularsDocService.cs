using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.COP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.COP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.COP;

namespace Logix.Application.Services.BCM.COP
{
    public class BcmCopProposalParticularsDocService : GenericQueryService<BcmCopProposalParticularsDoc, BcmCopProposalParticularsDocDto, BcmCopProposalParticularsDocVw>, IBcmCopProposalParticularsDocService
    {


        private readonly ICopRepositoryManager copManagerRepository;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmCopProposalParticularsDocService(IQueryRepository<BcmCopProposalParticularsDoc> queryRepository, ICopRepositoryManager copManagerRepository, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.copManagerRepository = copManagerRepository;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmCopProposalParticularsDocDto>> Add(BcmCopProposalParticularsDocDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCopProposalParticularsDocDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmCopProposalParticularsDoc>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;


                var newEntity = await copManagerRepository.BcmCopProposalParticularsDocRepository.AddAndReturn(item);

                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCopProposalParticularsDocDto>(newEntity);


                return await Result<BcmCopProposalParticularsDocDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmCopProposalParticularsDocDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await copManagerRepository.BcmCopProposalParticularsDocRepository.GetById(Id);
                if (item == null) return Result<BcmCopProposalParticularsDocDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                copManagerRepository.BcmCopProposalParticularsDocRepository.Update(item);
                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCopProposalParticularsDocDto>.SuccessAsync(_mapper.Map<BcmCopProposalParticularsDocDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCopProposalParticularsDocDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await copManagerRepository.BcmCopProposalParticularsDocRepository.GetById(Id);
                if (item == null) return Result<BcmCopProposalParticularsDocDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                copManagerRepository.BcmCopProposalParticularsDocRepository.Update(item);
                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCopProposalParticularsDocDto>.SuccessAsync(_mapper.Map<BcmCopProposalParticularsDocDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCopProposalParticularsDocDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmCopProposalParticularsDocEditDto>> Update(BcmCopProposalParticularsDocEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCopProposalParticularsDocEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await copManagerRepository.BcmCopProposalParticularsDocRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmCopProposalParticularsDocEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                copManagerRepository.BcmCopProposalParticularsDocRepository.Update(item);
                await copManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCopProposalParticularsDocEditDto>.SuccessAsync(_mapper.Map<BcmCopProposalParticularsDocEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCopProposalParticularsDocEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
