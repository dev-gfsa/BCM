using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.ATP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.ATP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.ATP;

namespace Logix.Application.Services.BCM.ATP
{
    public class BcmAtpTrainingService : GenericQueryService<BcmAtpTraining, BcmAtpTrainingDto, BcmAtpTrainingVw>, IBcmAtpTrainingService
    {


        private readonly IAtpManagerRepository atpManagerRepository;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmAtpTrainingService(IQueryRepository<BcmAtpTraining> queryRepository, IAtpManagerRepository atpManagerRepository, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.atpManagerRepository = atpManagerRepository;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmAtpTrainingDto>> Add(BcmAtpTrainingDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmAtpTrainingDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmAtpTraining>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;


                var newEntity = await atpManagerRepository.BcmAtpTrainingRepository.AddAndReturn(item);

                await atpManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmAtpTrainingDto>(newEntity);


                return await Result<BcmAtpTrainingDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmAtpTrainingDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await atpManagerRepository.BcmAtpTrainingRepository.GetById(Id);
                if (item == null) return Result<BcmAtpTrainingDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                atpManagerRepository.BcmAtpTrainingRepository.Update(item);
                await atpManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmAtpTrainingDto>.SuccessAsync(_mapper.Map<BcmAtpTrainingDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmAtpTrainingDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await atpManagerRepository.BcmAtpTrainingRepository.GetById(Id);
                if (item == null) return Result<BcmAtpTrainingDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                atpManagerRepository.BcmAtpTrainingRepository.Update(item);
                await atpManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmAtpTrainingDto>.SuccessAsync(_mapper.Map<BcmAtpTrainingDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmAtpTrainingDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmAtpTrainingEditDto>> Update(BcmAtpTrainingEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmAtpTrainingEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await atpManagerRepository.BcmAtpTrainingRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmAtpTrainingEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                atpManagerRepository.BcmAtpTrainingRepository.Update(item);
                await atpManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmAtpTrainingEditDto>.SuccessAsync(_mapper.Map<BcmAtpTrainingEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmAtpTrainingEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
