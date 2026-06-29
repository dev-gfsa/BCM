using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Main
{

    public class BcmVendorsController : BaseBCMMainApiController //Vendor 
    {
        private readonly IBCMMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 35;
        private readonly string[] _includes = { nameof(BcmVendorDto.BcmContact), nameof(BcmVendorDto.BcmEmployee) };

        public BcmVendorsController(IBCMMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.BcmVendorService.GetAll(c => c.IsDeleted == false, _includes);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmVendor, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("GetAll")]
        public async Task<ActionResult> GetAll(BcmVendorFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmVendorDto, bool>> filterExpression = u => u.IsDeleted == false
                                   && (u.Name.Contains(filter.Name) || string.IsNullOrEmpty(filter.Name))
                                   && (u.Description.Contains(filter.Description) || string.IsNullOrEmpty(filter.Description))
                                   && (u.Services.Contains(filter.Services) || string.IsNullOrEmpty(filter.Services))
                                   && (u.ContractExpiration.Contains(filter.ContractExpiration) || string.IsNullOrEmpty(filter.ContractExpiration))
                                   && (u.Address.Contains(filter.Address) || string.IsNullOrEmpty(filter.Address))
                                   && (u.BusinessImpact.Contains(filter.BusinessImpact) || string.IsNullOrEmpty(filter.BusinessImpact))

                                   && (u.ProductOffering.Contains(filter.ProductOffering) || string.IsNullOrEmpty(filter.ProductOffering))
                                   && (u.AssociationYear.Contains(filter.AssociationYear) || string.IsNullOrEmpty(filter.AssociationYear))
                                   && (u.ContactPerson.Contains(filter.ContactPerson) || string.IsNullOrEmpty(filter.ContactPerson))
                                   && (u.Designation.Contains(filter.Designation) || string.IsNullOrEmpty(filter.Designation))
                                   && (u.PhoneNo.Contains(filter.PhoneNo) || string.IsNullOrEmpty(filter.PhoneNo))
                                   && (u.EmailAddress.Contains(filter.EmailAddress) || string.IsNullOrEmpty(filter.EmailAddress))
                                   && (u.MobileNo.Contains(filter.MobileNo) || string.IsNullOrEmpty(filter.MobileNo))
                                   && (u.PostalAddress.Contains(filter.PostalAddress) || string.IsNullOrEmpty(filter.PostalAddress));
                string include = nameof(BcmVendorDto.BcmContact);

                var items = await mainServiceManager.BcmVendorService.GetAll(filterExpression, _includes);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmVendor, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmVendorFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmVendorDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                            && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                            && (u.Description.Contains(request.Filter.Description) || string.IsNullOrEmpty(request.Filter.Description))
                            && (u.Services.Contains(request.Filter.Services) || string.IsNullOrEmpty(request.Filter.Services))
                            && (u.ContractExpiration.Contains(request.Filter.ContractExpiration) || string.IsNullOrEmpty(request.Filter.ContractExpiration))
                            && (u.Address.Contains(request.Filter.Address) || string.IsNullOrEmpty(request.Filter.Address))
                            && (u.BusinessImpact.Contains(request.Filter.BusinessImpact) || string.IsNullOrEmpty(request.Filter.BusinessImpact))

                            && (u.ProductOffering.Contains(request.Filter.ProductOffering) || string.IsNullOrEmpty(request.Filter.ProductOffering))
                            && (u.AssociationYear.Contains(request.Filter.AssociationYear) || string.IsNullOrEmpty(request.Filter.AssociationYear))
                            && (u.ContactPerson.Contains(request.Filter.ContactPerson) || string.IsNullOrEmpty(request.Filter.ContactPerson))
                            && (u.Designation.Contains(request.Filter.Designation) || string.IsNullOrEmpty(request.Filter.Designation))
                            && (u.PhoneNo.Contains(request.Filter.PhoneNo) || string.IsNullOrEmpty(request.Filter.PhoneNo))
                            && (u.EmailAddress.Contains(request.Filter.EmailAddress) || string.IsNullOrEmpty(request.Filter.EmailAddress))
                            && (u.MobileNo.Contains(request.Filter.MobileNo) || string.IsNullOrEmpty(request.Filter.MobileNo))
                            && (u.PostalAddress.Contains(request.Filter.PostalAddress) || string.IsNullOrEmpty(request.Filter.PostalAddress))

                            && (request.Filter.BcmContactId == null || u.BcmContactId == request.Filter.BcmContactId)
                            && (request.Filter.BcmEmployeeId == null || u.BcmEmployeeId == request.Filter.BcmEmployeeId)
                            && (request.Filter.Id == null || u.Id == request.Filter.Id);
                }
                string include = nameof(BcmVendorDto.BcmContact);
                var itemsAll = await mainServiceManager.BcmVendorService.GetAll(filterExpression, _includes);
                IResult<IEnumerable<BcmVendorDto>> items = new Result<IEnumerable<BcmVendorDto>>
                {
                    Data = itemsAll.Data.Skip(request.Skip).Take(request.Take),
                    RowCount = itemsAll.Data.Count(),
                    Status = itemsAll.Status,
                    Succeeded = itemsAll.Succeeded,
                };
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmVendor, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmVendorFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await mainServiceManager.BcmVendorService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;

                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(c => c.Name.Contains(filter.Name));
                    }

                    var final = res.ToList();

                    return Ok(await Result<List<BcmVendorDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmVendor, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmVendorAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await mainServiceManager.BcmVendorService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmVendor, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmVendorEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await mainServiceManager.BcmVendorService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmVendor, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await mainServiceManager.BcmVendorService.GetOne(c => c.Id == id && c.IsDeleted == false, _includes);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmVendor, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await mainServiceManager.BcmVendorService.GetForUpdate<BcmVendorEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmVendor, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await mainServiceManager.BcmVendorService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmVendor, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetScreenId")]
        public async Task<IActionResult> GetScreenId()
        {
            try
            {
                var per = await permission.ScreenAllTPermission(_permissionId);
                return Ok(per);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
            }
        }
    }
}
