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
    public class BcmWcpSocialMediaCommunicationDuringCrisesService : GenericQueryService<BcmWcpSocialMediaCommunicationDuringCrises, BcmWcpSocialMediaCommunicationDuringCrisesDto, BcmWcpSocialMediaCommunicationDuringCrisesVw>, IBcmWcpSocialMediaCommunicationDuringCrisesService //BcmWcpSocialMediaCommunicationDuringCrises 
    {
        private readonly IBCMWCPRepositoryManager _bcmWCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmWcpSocialMediaCommunicationDuringCrisesService(IQueryRepository<BcmWcpSocialMediaCommunicationDuringCrises> queryRepository, IBCMWCPRepositoryManager wcpRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmWCPRepositoryManager = wcpRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmWcpSocialMediaCommunicationDuringCrisesDto>> Add(BcmWcpSocialMediaCommunicationDuringCrisesDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpSocialMediaCommunicationDuringCrisesDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmWcpSocialMediaCommunicationDuringCrises>(entity);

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
                    return await Result<BcmWcpSocialMediaCommunicationDuringCrisesDto>.FailAsync("Invalid date format in TimeofCommunication.");
                }
                var newEntity = await _bcmWCPRepositoryManager.BcmWcpSocialMediaCommunicationDuringCrisesRepository.AddAndReturn(item);

                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmWcpSocialMediaCommunicationDuringCrisesDto>(newEntity);


                return await Result<BcmWcpSocialMediaCommunicationDuringCrisesDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmWcpSocialMediaCommunicationDuringCrisesDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmWcpSocialMediaCommunicationDuringCrisesEditDto>> Update(BcmWcpSocialMediaCommunicationDuringCrisesEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmWcpSocialMediaCommunicationDuringCrisesEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmWCPRepositoryManager.BcmWcpSocialMediaCommunicationDuringCrisesRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmWcpSocialMediaCommunicationDuringCrisesEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmWCPRepositoryManager.BcmWcpSocialMediaCommunicationDuringCrisesRepository.Update(item);

            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpSocialMediaCommunicationDuringCrisesEditDto>.SuccessAsync(_mapper.Map<BcmWcpSocialMediaCommunicationDuringCrisesEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmWcpSocialMediaCommunicationDuringCrisesEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpSocialMediaCommunicationDuringCrisesRepository.GetById(Id);
            if (item == null) return Result<BcmWcpSocialMediaCommunicationDuringCrisesDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpSocialMediaCommunicationDuringCrisesRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpSocialMediaCommunicationDuringCrisesDto>.SuccessAsync(_mapper.Map<BcmWcpSocialMediaCommunicationDuringCrisesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpSocialMediaCommunicationDuringCrisesDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmWCPRepositoryManager.BcmWcpSocialMediaCommunicationDuringCrisesRepository.GetById(Id);
            if (item == null) return Result<BcmWcpSocialMediaCommunicationDuringCrisesDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmWCPRepositoryManager.BcmWcpSocialMediaCommunicationDuringCrisesRepository.Update(item);
            try
            {
                await _bcmWCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmWcpSocialMediaCommunicationDuringCrisesDto>.SuccessAsync(_mapper.Map<BcmWcpSocialMediaCommunicationDuringCrisesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmWcpSocialMediaCommunicationDuringCrisesDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

