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
    public class BcmWcpMediaCommunicationDuringCrisesService : GenericQueryService<BcmWcpMediaCommunicationDuringCrises, BcmWcpMediaCommunicationDuringCrisesDto, BcmWcpMediaCommunicationDuringCrisesVw>, IBcmWcpMediaCommunicationDuringCrisesService //BcmWcpMediaCommunicationDuringCrises 
    {
        private readonly IBCMWCPRepositoryManager _bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmWcpMediaCommunicationDuringCrisesService(IQueryRepository<BcmWcpMediaCommunicationDuringCrises> queryRepository, IBCMWCPRepositoryManager wcpRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmWCPRepositoryManager = wcpRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmWcpMediaCommunicationDuringCrisesDto>> Add(BcmWcpMediaCommunicationDuringCrisesDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpMediaCommunicationDuringCrisesDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmWcpMediaCommunicationDuringCrises>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                DateTime communicationDate;
                if (DateTime.TryParse(entity.TimeofCommunication.ToString(), out communicationDate))
                {
                    // إنشاء كائن جديد مع التاريخ المدخل ووقت النظام الحالي
                    item.TimeofCommunication = new DateTime(
                        communicationDate.Year,
                        communicationDate.Month,
                        communicationDate.Day,
                        DateTime.UtcNow.Hour,
                        DateTime.UtcNow.Minute,
                        DateTime.UtcNow.Second
                    );
                }
                else
                {
                    // التعامل مع الخطأ إذا لم يكن TimeofCommunication يحتوي على قيمة صحيحة
                    return await Result<BcmWcpMediaCommunicationDuringCrisesDto>.FailAsync("Invalid date format in TimeofCommunication.");
                }

                var newEntity = await _bcmWCPRepositoryManager.BcmWcpMediaCommunicationDuringCrisesRepository.AddAndReturn(item);

                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpMediaCommunicationDuringCrisesDto>(newEntity);


                return await Result<BcmWcpMediaCommunicationDuringCrisesDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpMediaCommunicationDuringCrisesDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmWcpMediaCommunicationDuringCrisesEditDto>> Update(BcmWcpMediaCommunicationDuringCrisesEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpMediaCommunicationDuringCrisesEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmWCPRepositoryManager.BcmWcpMediaCommunicationDuringCrisesRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmWcpMediaCommunicationDuringCrisesEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmWCPRepositoryManager.BcmWcpMediaCommunicationDuringCrisesRepository.Update(item);

            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpMediaCommunicationDuringCrisesEditDto>.SuccessAsync(_mapper.Map<BcmWcpMediaCommunicationDuringCrisesEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpMediaCommunicationDuringCrisesEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpMediaCommunicationDuringCrisesRepository.GetById(Id);
            if (item == null) return Result<BcmWcpMediaCommunicationDuringCrisesDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpMediaCommunicationDuringCrisesRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpMediaCommunicationDuringCrisesDto>.SuccessAsync(_mapper.Map<BcmWcpMediaCommunicationDuringCrisesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpMediaCommunicationDuringCrisesDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpMediaCommunicationDuringCrisesRepository.GetById(Id);
            if (item == null) return Result<BcmWcpMediaCommunicationDuringCrisesDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpMediaCommunicationDuringCrisesRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpMediaCommunicationDuringCrisesDto>.SuccessAsync(_mapper.Map<BcmWcpMediaCommunicationDuringCrisesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpMediaCommunicationDuringCrisesDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

