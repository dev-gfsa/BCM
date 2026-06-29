using System.Globalization;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Main
{
    public class SaveFileVM
    {
        public IFormFile? File { get; set; }
        public string? SavePath { get; set; }
    }


    public class FilesController : BaseMainApiController
    {
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IFilesHelpers filesHelper;
        private readonly IMainServiceManager mainServiceManager;
        private readonly ILogger _logger;


        public FilesController(IFilesHelpers filesHelper, ISessionHelper session, ILocalizationService localization, IMainServiceManager mainServiceManager, ILogger _logger)
        {
            this.filesHelper = filesHelper;
            this.session = session;
            this.localization = localization;
            this.mainServiceManager = mainServiceManager;
            this._logger = _logger;
        }

        [HttpPost("SaveFile")]
        [DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> SaveFile([FromForm] SaveFileVM obj)
        {
            try

            {
                if (obj.File == null)
                    return Ok(await Result<string>.FailAsync("File is null"));
                //var SavePath = "test";
                var addFile = await filesHelper.SaveFile(obj.File, obj.SavePath ?? "test");
                return Ok(await Result<string>.SuccessAsync(addFile));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"{ex.Message}"));
            }
        }


        [HttpPost("SaveUserPhoto")]
        [DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveUserPhoto([FromForm] IFormFile file, [FromForm] string savePath)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { Message = "UserPhoto is null or empty" });

                if (string.IsNullOrEmpty(savePath))
                    return BadRequest(new { Message = "SavePath is missing" });

                var savedFilePath = await filesHelper.SaveFile(file, savePath);
                if (string.IsNullOrEmpty(savedFilePath))
                    return StatusCode(500, new { Message = "File saving failed" });

                return Ok(new { Success = true, FilePath = savedFilePath });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal Server Error", Details = ex.Message });
            }
        }


        [HttpPost("SaveFile2")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<ActionResult> SaveFile2(IFormFile file, string SavePath)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest("No file uploaded.");
                }

                var addFile = await filesHelper.SaveFile(file, SavePath);
                if (string.IsNullOrEmpty(addFile))
                {
                    return StatusCode(500, "File could not be saved.");
                }

                return Ok(await Result<string>.SuccessAsync(addFile));
            }
            catch (Exception ex)
            {
                // Log the exception to investigate further
                _logger.LogError(ex, "Error while saving file.");
                return StatusCode(500, $"Error while saving the file: {ex.Message}");
            }
        }


        [HttpPost("SaveFile3")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<ActionResult> SaveFile3([FromForm] IFormFile file, string SavePath)
        {
            try
            {
                //var SavePath = "wwwroot/Documents/DocumentFiles";
                var addFile = await filesHelper.SaveFile(file, SavePath);
                return Ok(await Result<string>.SuccessAsync(addFile));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"{ex.Message}"));
            }
        }



        //[HttpDelete("Delete")]
        //public async Task<IActionResult> Delete(long id)
        //{
        //    try
        //    {
        //        if (id <= 0)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

        //        var delete = await mainServiceManager.SysFileService.Remove(id);
        //        return Ok(delete);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in Delete File , MESSAGE: {ex.Message}"));
        //    }
        //}
        [HttpDelete("DeleteUserPhoto")]
        public async Task<IActionResult> DeleteUserPhoto(long userId)
        {
            try
            {
                // جلب مسار الصورة
                var userPhotoPath = await mainServiceManager.SysUserService.GetUserPhotoPathAsync(userId);

                if (string.IsNullOrEmpty(userPhotoPath))
                    return Ok(await Result.FailAsync("User photo not found."));

                // حذف الملف فعليًا
                var deleteResult = filesHelper.DeleteFile(userPhotoPath);

                if (deleteResult)
                {
                    // إزالة المسار من قاعدة البيانات
                    var updateResult = await mainServiceManager.SysUserService.RemoveUserPhotoPathAsync(userId);
                    if (updateResult)
                        return Ok(await Result<string>.SuccessAsync("User photo deleted successfully."));
                }

                return Ok(await Result.FailAsync("Failed to delete user photo."));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Error while deleting user photo: {ex.Message}"));
            }
        }


        //  لايجاد جميع الملفات التابعه لعنصر وقت التعديل  
        //[HttpGet("GetFiles")]
        //public async Task<IActionResult> GetFiles(long primaryKey, long tableId)
        //{
        //    try
        //    {
        //        var item = await mainServiceManager.SysFileService.GetAll(x => x.TableId == tableId && x.PrimaryKey == primaryKey && x.IsDeleted == false);
        //        return Ok(item);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result<SysFileDto>.FailAsync($"====== Exp in GetFiles, MESSAGE: {ex.Message}"));
        //    }
        //}


        //  تستخدم هذه الدالة غالبا لاضافة ملف من شاشة التعديل 

        [HttpGet("GetUserPhoto")]
        public async Task<IActionResult> GetUserPhoto(long userId)
        {
            try
            {
                // الحصول على مسار الصورة من قاعدة البيانات أو أي مصدر آخر
                var userPhotoPath = await mainServiceManager.SysUserService.GetUserPhotoPath(userId);

                if (string.IsNullOrEmpty(userPhotoPath))
                    return Ok(await Result.FailAsync("User photo not found."));

                // التأكد من أن الصورة موجودة في النظام
                if (!System.IO.File.Exists(userPhotoPath))
                    return Ok(await Result.FailAsync("File does not exist."));

                var fileStream = System.IO.File.OpenRead(userPhotoPath);
                return File(fileStream, "image/jpeg"); // أو نوع الملف حسب الامتداد
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Error while fetching user photo: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(SaveFileEditDto obj)
        {
            try
            {
                var newFile = new SysFileDto
                {
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.Now,
                    FileUrl = obj.FileURL,
                    IsDeleted = false,
                    FileName = obj.FileName,
                    FileDate = DateTime.UtcNow.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture),
                    PrimaryKey = obj.primaryKey,
                    TableId = obj.tableId
                };
                var addFile = await mainServiceManager.SysFileService.Add(newFile);
                return Ok(addFile);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"{ex.Message}"));
            }
        }

    }
}
