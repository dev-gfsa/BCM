using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.WCP;
using Logix.Application.Wrapper;

using Logix.Domain.BCM.WCP;

namespace Logix.Application.Services.BCM.WCP

{
    public class BcmWcpCommMapsSubFactService : GenericQueryService<BcmWcpCommMapsSubFact, BcmWcpCommMapsSubFactDto, BcmWcpCommMapsSubFactsVw>, IBcmWcpCommMapsSubFactService
    {


        private readonly IBCMWCPRepositoryManager bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmWcpCommMapsSubFactService(IQueryRepository<BcmWcpCommMapsSubFact> queryRepository, IBCMWCPRepositoryManager bcmWCPRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmWCPRepositoryManager = bcmWCPRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmWcpCommMapsSubFactDto>> Add(BcmWcpCommMapsSubFactDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpCommMapsSubFactDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmWcpCommMapsSubFact>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.Now;

                var newEntity = await bcmWCPRepositoryManager.BcmWcpCommMapsSubFactRepository.AddAndReturn(item);

                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpCommMapsSubFactDto>(newEntity);


                return await Result<BcmWcpCommMapsSubFactDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpCommMapsSubFactDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpCommMapsSubFactRepository.GetById(Id);
                if (item == null) return Result<BcmWcpCommMapsSubFactDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmWCPRepositoryManager.BcmWcpCommMapsSubFactRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpCommMapsSubFactDto>.SuccessAsync(_mapper.Map<BcmWcpCommMapsSubFactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpCommMapsSubFactDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpCommMapsSubFactRepository.GetById(Id);
                if (item == null) return Result<BcmWcpCommMapsSubFactDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmWCPRepositoryManager.BcmWcpCommMapsSubFactRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpCommMapsSubFactDto>.SuccessAsync(_mapper.Map<BcmWcpCommMapsSubFactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpCommMapsSubFactDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmWcpCommMapsSubFactEditDto>> Update(BcmWcpCommMapsSubFactEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpCommMapsSubFactEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpCommMapsSubFactRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmWcpCommMapsSubFactEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmWCPRepositoryManager.BcmWcpCommMapsSubFactRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpCommMapsSubFactEditDto>.SuccessAsync(_mapper.Map<BcmWcpCommMapsSubFactEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpCommMapsSubFactEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}

