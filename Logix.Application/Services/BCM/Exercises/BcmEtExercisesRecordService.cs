using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Excersise;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Excersise;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Services.BCM.Excersise
{
    public class BcmEtExercisesRecordService : GenericQueryService<BcmEtExercisesRecord, BcmEtExercisesRecordDto, BcmEtExercisesRecordVw>, IBcmEtExercisesRecordService

    {

        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly string wwwroot = "wwwroot\\";
        private string path = "Documents\\DocumentFiles";
        private readonly string[] allowedFileExtensions = new string[] { ".jpg", ".jpeg", ".png", ".pdf", ".xlsx", ".xlsm", ".xltx", ".xls", ".doc", ".docx", ".dot", ".docm" };

        public BcmEtExercisesRecordService(IQueryRepository<BcmEtExercisesRecord> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtExercisesRecordAddDto>> Add(BcmEtExercisesRecordAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmEtExercisesRecordAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");
            try
            {
                if (entity.File != null && entity.File.Length > 0)
                {
                    if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.IndexOf('.'))))
                    {
                        var filpath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "-" + entity.File.FileName);
                        var item = _mapper.Map<BcmEtExercisesRecord>(entity);
                        item.IsDeleted = false;
                        item.CreatedOn = DateTime.UtcNow;
                        item.CreatedBy = session.UserId;
                        item.Url = filpath;

                        path = wwwroot + path;
                        filpath = wwwroot + filpath;

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        using (var stream = System.IO.File.Create(filpath))
                        {
                            await entity.File.CopyToAsync(stream);
                        }

                        var result = await _repositoryManager.BcmEtExercisesRecordRepository.AddAndReturn(item);
                        await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                        return await Result<BcmEtExercisesRecordAddDto>.SuccessAsync(_mapper.Map<BcmEtExercisesRecordAddDto>(item), "item added successfully");


                    }

                    return await Result<BcmEtExercisesRecordAddDto>.FailAsync($"EXP in {GetType()}, Meesage: allowed File Extensions {allowedFileExtensions}");


                }
                else
                {
                    var item = _mapper.Map<BcmEtExercisesRecord>(entity);
                    item.IsDeleted = false;
                    item.CreatedOn = DateTime.UtcNow;
                    item.CreatedBy = session.UserId;

                    var result = await _repositoryManager.BcmEtExercisesRecordRepository.AddAndReturn(item);
                    await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    return await Result<BcmEtExercisesRecordAddDto>.SuccessAsync(_mapper.Map<BcmEtExercisesRecordAddDto>(item), "item added successfully");

                }
                //return await Result<BcmEtExercisesRecordAddDto>.FailAsync($"EXP in {GetType()}, Meesage: File Length is {entity.File?.Length}");

            }
            catch (Exception exc)
            {
                return await Result<BcmEtExercisesRecordAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<BcmEtExercisesRecordEditDto>> Update(BcmEtExercisesRecordEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtExercisesRecordRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtExercisesRecordEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            _mapper.Map(entity, item);
            item.ModifiedBy = session.UserId;
            item.ModifiedOn = DateTime.UtcNow;
            if (string.IsNullOrEmpty(entity.Url))
                if (entity.File != null && entity.File.Length > 0)

                    if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.IndexOf('.'))))
                    {



                        var filpath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "-" + entity.File.FileName);

                        item.Url = filpath;
                        item.ModifiedOn = DateTime.UtcNow;
                        item.ModifiedBy = session.UserId;

                        path = wwwroot + path;
                        filpath = wwwroot + filpath;

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        using (var stream = System.IO.File.Create(filpath))
                        {
                            await entity.File.CopyToAsync(stream);
                        }

                    }



            try
            {

                _repositoryManager.BcmEtExercisesRecordRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtExercisesRecordEditDto>.SuccessAsync(_mapper.Map<BcmEtExercisesRecordEditDto>(item), $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtExercisesRecordEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtExercisesRecordRepository.GetById(Id);
            if (result == null) return await Result<BcmEtExercisesRecordDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtExercisesRecordRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtExercisesRecordDto>.SuccessAsync(_mapper.Map<BcmEtExercisesRecordDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtExercisesRecordDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
