using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Main;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Services.BCM.Main
{
    public class BcmAssetFileService : GenericQueryService<BcmAssetFile, BcmAssetFileDto, BcmAssetFile>, IBcmAssetFileService //Application 
    {
        private readonly IBCMMainRepositoryManager _bCMMainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly string wwwroot = "wwwroot\\";
        private string path = "Documents\\AssetFiles";
        private readonly string[] allowedFileExtensions = new string[] { ".jpg", ".jpeg", ".png", ".pdf" };

        public BcmAssetFileService(IQueryRepository<BcmAssetFile> queryRepository, IBCMMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bCMMainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmAssetFileAddDto>> Add(BcmAssetFileAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmAssetFileAddDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                int count = 0;
                List<BcmAssetFile> items = new List<BcmAssetFile>();

                foreach (var file in entity.Files)
                {
                    if (file != null && file.Length > 0)
                    {
                        if (allowedFileExtensions.Contains(file.FileName.Substring(file.FileName.LastIndexOf('.'))))
                        {
                            var filePath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "_" + file.FileName);

                            BcmAssetFile bcmAssetFile = new BcmAssetFile
                            {
                                BcmAssetId = entity.BcmAssetId,
                                FileName = file.FileName,
                                FilePath = filePath,
                                CreatedBy = session.UserId,
                                CreatedOn = DateTime.UtcNow
                            };
                            path = wwwroot + path;
                            filePath = wwwroot + filePath;

                            if (!Directory.Exists(path))
                                Directory.CreateDirectory(path);

                            using (var stream = System.IO.File.Create(filePath))
                            {
                                await file.CopyToAsync(stream);
                            }
                            items.Add(bcmAssetFile);
                            count++;
                        }
                    }
                }
                var newEntity = await _bCMMainRepositoryManager.BcmAssetFileRepository.Addlist(items);
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmAssetFileAddDto>.SuccessAsync(count + " item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmAssetFileAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmAssetFileEditDto>> Update(BcmAssetFileEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmAssetFileEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _bCMMainRepositoryManager.BcmAssetFileRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmAssetFileEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMMainRepositoryManager.BcmAssetFileRepository.Update(item);

            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmAssetFileEditDto>.SuccessAsync(_mapper.Map<BcmAssetFileEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmAssetFileEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmAssetFileRepository.GetById(Id);
            if (item == null) return Result<BcmAssetFileDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmAssetFileRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmAssetFileDto>.SuccessAsync(_mapper.Map<BcmAssetFileDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmAssetFileDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmAssetFileRepository.GetById(Id);
            if (item == null) return Result<BcmAssetFileDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmAssetFileRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmAssetFileDto>.SuccessAsync(_mapper.Map<BcmAssetFileDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmAssetFileDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
