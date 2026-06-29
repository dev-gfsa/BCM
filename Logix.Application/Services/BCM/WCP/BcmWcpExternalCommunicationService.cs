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
    public class BcmWcpExternalCommunicationService : GenericQueryService<BcmWcpExternalCommunication, BcmWcpExternalCommunicationDto, BcmWcpExternalCommunicationVw>, IBcmWcpExternalCommunicationService
    {


        private readonly IBCMWCPRepositoryManager bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmWcpExternalCommunicationService(IQueryRepository<BcmWcpExternalCommunication> queryRepository, IBCMWCPRepositoryManager bcmWCPRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmWCPRepositoryManager = bcmWCPRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmWcpExternalCommunicationDto>> Add(BcmWcpExternalCommunicationDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpExternalCommunicationDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmWcpExternalCommunication>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.Now;

                var newEntity = await bcmWCPRepositoryManager.BcmWcpExternalCommunicationRepository.AddAndReturn(item);

                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpExternalCommunicationDto>(newEntity);


                return await Result<BcmWcpExternalCommunicationDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpExternalCommunicationDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpExternalCommunicationRepository.GetById(Id);
                if (item == null) return Result<BcmWcpExternalCommunicationDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmWCPRepositoryManager.BcmWcpExternalCommunicationRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpExternalCommunicationDto>.SuccessAsync(_mapper.Map<BcmWcpExternalCommunicationDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpExternalCommunicationDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpExternalCommunicationRepository.GetById(Id);
                if (item == null) return Result<BcmWcpExternalCommunicationDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmWCPRepositoryManager.BcmWcpExternalCommunicationRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpExternalCommunicationDto>.SuccessAsync(_mapper.Map<BcmWcpExternalCommunicationDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpExternalCommunicationDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmWcpExternalCommunicationEditDto>> Update(BcmWcpExternalCommunicationEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpExternalCommunicationEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpExternalCommunicationRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmWcpExternalCommunicationEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmWCPRepositoryManager.BcmWcpExternalCommunicationRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpExternalCommunicationEditDto>.SuccessAsync(_mapper.Map<BcmWcpExternalCommunicationEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpExternalCommunicationEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

