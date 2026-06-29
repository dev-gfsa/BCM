using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.ITDRP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Services.BCM.ITDRP
{
    public class BcmExternalCommunicationChannelService : GenericQueryService<BcmExternalCommunicationChannel, BcmExternalCommunicationChannelDto, BcmExternalCommunicationChannel>, IBcmExternalCommunicationChannelService
    {


        private readonly IBCMItdrpRepositoryManager bcmitdrpRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmExternalCommunicationChannelService(IQueryRepository<BcmExternalCommunicationChannel> queryRepository, IBCMItdrpRepositoryManager bcmitdrpRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmitdrpRepositoryManager = bcmitdrpRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmExternalCommunicationChannelDto>> Add(BcmExternalCommunicationChannelDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmExternalCommunicationChannelDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmExternalCommunicationChannel>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmitdrpRepositoryManager.BcmExternalCommunicationChannelRepository.AddAndReturn(item);

                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmExternalCommunicationChannelDto>(newEntity);


                return await Result<BcmExternalCommunicationChannelDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmExternalCommunicationChannelDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmitdrpRepositoryManager.BcmExternalCommunicationChannelRepository.GetById(Id);
                if (item == null) return Result<BcmExternalCommunicationChannelDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmitdrpRepositoryManager.BcmExternalCommunicationChannelRepository.Update(item);
                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmExternalCommunicationChannelDto>.SuccessAsync(_mapper.Map<BcmExternalCommunicationChannelDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmExternalCommunicationChannelDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmExternalCommunicationChannelEditDto>> Update(BcmExternalCommunicationChannelEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmExternalCommunicationChannelEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmitdrpRepositoryManager.BcmExternalCommunicationChannelRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmExternalCommunicationChannelEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmitdrpRepositoryManager.BcmExternalCommunicationChannelRepository.Update(item);
                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmExternalCommunicationChannelEditDto>.SuccessAsync(_mapper.Map<BcmExternalCommunicationChannelEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmExternalCommunicationChannelEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
