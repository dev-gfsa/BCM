using System.Globalization;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Extensions;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Domain.Main;

namespace Logix.API.Helpers
{
    public interface IFilesHelpers
    {
        Task<bool> SaveFiles(long primaryKey, long tableId, int fileType = 0);
        Task<string> SaveFile(IFormFile file, string savePath = "text", int fileType = 0);
        bool DeleteFile(string filePath); // تعريف الدالة الجديدة


    }

    public class FilesHelpers : IFilesHelpers
    {
        private readonly ISysFileService fileService;
        private readonly ISysCustomerFileService customerFileService;
        private readonly IWebHostEnvironment env;
        private readonly ISession _session;
        public FilesHelpers(ISysFileService fileService, ISysCustomerFileService customerFileService, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment env)
        {
            this.fileService = fileService;
            this.customerFileService = customerFileService;
            this.env = env;
            this._session = httpContextAccessor.HttpContext.Session;
        }

        public async Task<string> SaveFile(IFormFile file, string savePath, int fileType = 0)
        {
            try
            {
                string fname = "";
                string unqName = "";
                string ext = "";
                var userId = _session.GetData<SysUser>("user").UserId;
                if (file != null && file.Length > 0)
                {
                    string tempFileName = Path.GetTempFileName();
                    ext = Path.GetExtension(file.FileName);
                    string attFolder = Path.Combine(env.WebRootPath, savePath);
                    if (!Directory.Exists(attFolder))
                    {
                        Directory.CreateDirectory(attFolder);
                    }
                    unqName = String.Format("{0}{1}{2}", userId, DateTime.Now.ToString("ddmmyyhhmmssfff"), ext); //Guid.NewGuid().ToString().Substring(0, 10) + ext);

                    fname = Path.Combine(attFolder, unqName);
                    using (FileStream str = new FileStream(fname, FileMode.Create))
                    {
                        file.CopyTo(str);
                    }

                    return Path.Combine(savePath, unqName);
                }

                return string.Empty;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }

        }

        public async Task<bool> SaveFiles(long primaryKey, long tableId, int fileType = 0)
        {
            try
            {
                var files = _session.GetData<List<SysFileDto>>(SessionKeys.AddTempFiles);
                files = files.Where(f => f.TableId == tableId).ToList();
                if (files != null)
                {
                    foreach (var file in files)
                    {
                        string fname = "";
                        string unqName = "";
                        if (file != null)
                        {
                            string attFolder = Path.DirectorySeparatorChar + FilesPath.AllFiles;
                            unqName = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) + file.FileExt;
                            fname = Path.Join(attFolder, unqName);

                            string permFilePath = Path.Join(env.WebRootPath, fname);
                            //System.IO.File.Copy(file.FileUrl??"", permFilePath, true);
                            if (file.IsFormScreen == 0)
                            {
                                System.IO.File.Copy(file.FileUrl ?? "", permFilePath, true);
                            }
                            if (System.IO.File.Exists(file.FileUrl))
                            {
                                System.IO.File.Delete(file.FileUrl);
                            }
                            file.Id = 0;
                            file.CreatedOn = DateTime.Now;
                            file.PrimaryKey = primaryKey;
                            file.TableId = int.TryParse(tableId.ToString(), out int result) ? result : 0;
                            file.FileType = fileType;
                            file.FileUrl = fname;
                            file.FileDescription = file.FileDescription == null ? "" : file.FileDescription;

                            // save to database
                            var addRes = await fileService.Add(file);

                        }
                    }

                    _session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());
                }
                else
                {
                    // ModelState.AddModelError(string.Empty, "=== There is no attachements founded ====");

                }

                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }


    }
}