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
    public class BcmWcpRecordsDocService : GenericQueryService<BcmWcpRecordsDoc, BcmWcpRecordsDocDto, BcmWcpRecordsDocsVw>, IBcmWcpRecordsDocService
    {


        private readonly IBCMWCPRepositoryManager bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmWcpRecordsDocService(IQueryRepository<BcmWcpRecordsDoc> queryRepository, IBCMWCPRepositoryManager bcmWCPRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmWCPRepositoryManager = bcmWCPRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmWcpRecordsDocDto>> Add(BcmWcpRecordsDocDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpRecordsDocDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmWcpRecordsDoc>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.Now;

                var newEntity = await bcmWCPRepositoryManager.BcmWcpRecordsDocRepository.AddAndReturn(item);

                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpRecordsDocDto>(newEntity);


                return await Result<BcmWcpRecordsDocDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpRecordsDocDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpRecordsDocRepository.GetById(Id);
                if (item == null) return Result<BcmWcpRecordsDocDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmWCPRepositoryManager.BcmWcpRecordsDocRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpRecordsDocDto>.SuccessAsync(_mapper.Map<BcmWcpRecordsDocDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpRecordsDocDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpRecordsDocRepository.GetById(Id);
                if (item == null) return Result<BcmWcpRecordsDocDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmWCPRepositoryManager.BcmWcpRecordsDocRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpRecordsDocDto>.SuccessAsync(_mapper.Map<BcmWcpRecordsDocDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpRecordsDocDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmWcpRecordsDocEditDto>> Update(BcmWcpRecordsDocEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpRecordsDocEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpRecordsDocRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmWcpRecordsDocEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmWCPRepositoryManager.BcmWcpRecordsDocRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpRecordsDocEditDto>.SuccessAsync(_mapper.Map<BcmWcpRecordsDocEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpRecordsDocEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

