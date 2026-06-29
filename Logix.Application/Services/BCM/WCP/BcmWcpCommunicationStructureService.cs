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
    public class BcmWcpCommunicationStructureService : GenericQueryService<BcmWcpCommunicationStructure, BcmWcpCommunicationStructureDto, BcmWcpCommunicationStructureVw>, IBcmWcpCommunicationStructureService
    {


        private readonly IBCMWCPRepositoryManager bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmWcpCommunicationStructureService(IQueryRepository<BcmWcpCommunicationStructure> queryRepository, IBCMWCPRepositoryManager bcmWCPRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmWCPRepositoryManager = bcmWCPRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmWcpCommunicationStructureDto>> Add(BcmWcpCommunicationStructureDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpCommunicationStructureDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmWcpCommunicationStructure>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.Now;

                var newEntity = await bcmWCPRepositoryManager.BcmWcpCommunicationStructureRepository.AddAndReturn(item);

                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpCommunicationStructureDto>(newEntity);


                return await Result<BcmWcpCommunicationStructureDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpCommunicationStructureDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpCommunicationStructureRepository.GetById(Id);
                if (item == null) return Result<BcmWcpCommunicationStructureDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmWCPRepositoryManager.BcmWcpCommunicationStructureRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpCommunicationStructureDto>.SuccessAsync(_mapper.Map<BcmWcpCommunicationStructureDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpCommunicationStructureDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpCommunicationStructureRepository.GetById(Id);
                if (item == null) return Result<BcmWcpCommunicationStructureDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmWCPRepositoryManager.BcmWcpCommunicationStructureRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpCommunicationStructureDto>.SuccessAsync(_mapper.Map<BcmWcpCommunicationStructureDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpCommunicationStructureDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmWcpCommunicationStructureEditDto>> Update(BcmWcpCommunicationStructureEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpCommunicationStructureEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpCommunicationStructureRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmWcpCommunicationStructureEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmWCPRepositoryManager.BcmWcpCommunicationStructureRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpCommunicationStructureEditDto>.SuccessAsync(_mapper.Map<BcmWcpCommunicationStructureEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpCommunicationStructureEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

