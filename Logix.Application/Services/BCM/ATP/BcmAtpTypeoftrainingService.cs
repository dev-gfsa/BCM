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
    public class BcmAtpTypeoftrainingService : GenericQueryService<BcmAtpTypeoftraining, BcmAtpTypeoftrainingDto, BcmAtpTypeoftraining>, IBcmAtpTypeoftrainingService
    {


        private readonly IAtpManagerRepository atpManagerRepository;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmAtpTypeoftrainingService(IQueryRepository<BcmAtpTypeoftraining> queryRepository, IAtpManagerRepository atpManagerRepository, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.atpManagerRepository = atpManagerRepository;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmAtpTypeoftrainingDto>> Add(BcmAtpTypeoftrainingDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmAtpTypeoftrainingDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmAtpTypeoftraining>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;


                var newEntity = await atpManagerRepository.BcmAtpTypeoftrainingRepository.AddAndReturn(item);

                await atpManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmAtpTypeoftrainingDto>(newEntity);


                return await Result<BcmAtpTypeoftrainingDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmAtpTypeoftrainingDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await atpManagerRepository.BcmAtpTypeoftrainingRepository.GetById(Id);
                if (item == null) return Result<BcmAtpTypeoftrainingDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                atpManagerRepository.BcmAtpTypeoftrainingRepository.Update(item);
                await atpManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmAtpTypeoftrainingDto>.SuccessAsync(_mapper.Map<BcmAtpTypeoftrainingDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmAtpTypeoftrainingDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await atpManagerRepository.BcmAtpTypeoftrainingRepository.GetById(Id);
                if (item == null) return Result<BcmAtpTypeoftrainingDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                atpManagerRepository.BcmAtpTypeoftrainingRepository.Update(item);
                await atpManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmAtpTypeoftrainingDto>.SuccessAsync(_mapper.Map<BcmAtpTypeoftrainingDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmAtpTypeoftrainingDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmAtpTypeoftrainingEditDto>> Update(BcmAtpTypeoftrainingEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmAtpTypeoftrainingEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await atpManagerRepository.BcmAtpTypeoftrainingRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmAtpTypeoftrainingEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                atpManagerRepository.BcmAtpTypeoftrainingRepository.Update(item);
                await atpManagerRepository.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmAtpTypeoftrainingEditDto>.SuccessAsync(_mapper.Map<BcmAtpTypeoftrainingEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmAtpTypeoftrainingEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
