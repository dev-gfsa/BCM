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
    public class BcmWcpEmployeeCommunicationDuringCrisesService : GenericQueryService<BcmWcpEmployeeCommunicationDuringCrises, BcmWcpEmployeeCommunicationDuringCrisesDto, BcmWcpEmployeeCommunicationDuringCrisesVw>, IBcmWcpEmployeeCommunicationDuringCrisesService
    {


        private readonly IBCMWCPRepositoryManager bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmWcpEmployeeCommunicationDuringCrisesService(IQueryRepository<BcmWcpEmployeeCommunicationDuringCrises> queryRepository, IBCMWCPRepositoryManager bcmWCPRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmWCPRepositoryManager = bcmWCPRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmWcpEmployeeCommunicationDuringCrisesDto>> Add(BcmWcpEmployeeCommunicationDuringCrisesDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpEmployeeCommunicationDuringCrisesDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmWcpEmployeeCommunicationDuringCrises>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.Now;

                var newEntity = await bcmWCPRepositoryManager.BcmWcpEmployeeCommunicationDuringCrisesRepository.AddAndReturn(item);

                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpEmployeeCommunicationDuringCrisesDto>(newEntity);


                return await Result<BcmWcpEmployeeCommunicationDuringCrisesDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpEmployeeCommunicationDuringCrisesDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpEmployeeCommunicationDuringCrisesRepository.GetById(Id);
                if (item == null) return Result<BcmWcpEmployeeCommunicationDuringCrisesDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmWCPRepositoryManager.BcmWcpEmployeeCommunicationDuringCrisesRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpEmployeeCommunicationDuringCrisesDto>.SuccessAsync(_mapper.Map<BcmWcpEmployeeCommunicationDuringCrisesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpEmployeeCommunicationDuringCrisesDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpEmployeeCommunicationDuringCrisesRepository.GetById(Id);
                if (item == null) return Result<BcmWcpEmployeeCommunicationDuringCrisesDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmWCPRepositoryManager.BcmWcpEmployeeCommunicationDuringCrisesRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpEmployeeCommunicationDuringCrisesDto>.SuccessAsync(_mapper.Map<BcmWcpEmployeeCommunicationDuringCrisesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpEmployeeCommunicationDuringCrisesDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmWcpEmployeeCommunicationDuringCrisesEditDto>> Update(BcmWcpEmployeeCommunicationDuringCrisesEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpEmployeeCommunicationDuringCrisesEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmWCPRepositoryManager.BcmWcpEmployeeCommunicationDuringCrisesRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmWcpEmployeeCommunicationDuringCrisesEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmWCPRepositoryManager.BcmWcpEmployeeCommunicationDuringCrisesRepository.Update(item);
                await bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpEmployeeCommunicationDuringCrisesEditDto>.SuccessAsync(_mapper.Map<BcmWcpEmployeeCommunicationDuringCrisesEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpEmployeeCommunicationDuringCrisesEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

