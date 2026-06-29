using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.MVC.Areas.ACC.ViewModels;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Principal;

namespace Logix.MVC.Areas.ACC.Controllers
{
    [Area("ACC")]
    public class AccountsController : Controller
    {
     
        private readonly IAccServiceManager accServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ISession _session;
        public AccountsController(
            IAccServiceManager accServiceManager,
            IHrServiceManager hrServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IFilesHelper filesHelper,
            IDDListHelper listHelper
            )
        {
          
            this.accServiceManager = accServiceManager;
            this.hrServiceManager = hrServiceManager;
            this._exportService = exportService;
            this.permission = permission;
            this.env = env;
            this.filesHelper = filesHelper;
            this.listHelper = listHelper;
            _session = httpContextAccessor.HttpContext.Session;
        }
        public async Task< IActionResult> TreeView()
        {
            List<AccountVM> accountVMs = new List<AccountVM>();
           var accounts =  await accServiceManager.AccAccountService.GetAll();
            foreach ( var account in accounts.Data )
            {
                accountVMs.Add(new AccountVM { AccAccountId=account.AccAccountId,AccAccountName=account.AccAccountName,AccAccountParentId=account.AccAccountId});
            }
            var rootAccounts = BuildAccountTree(accountVMs, null);

            return View(rootAccounts);


        }
        public async Task<IActionResult> Tree1()
        {
            List<AccountVM> accountVMs = new List<AccountVM>();
            var accounts = await accServiceManager.AccAccountService.GetAll();
            foreach (var account in accounts.Data)
            {
                accountVMs.Add(new AccountVM { AccAccountId = account.AccAccountId, AccAccountName = account.AccAccountName, AccAccountParentId = account.AccAccountId });
            }
          
            var hierarchicalAccounts = BuildHierarchy(accountVMs, null);

            return View(accountVMs);
        }
        public async Task<IActionResult> GetAccounts()

        {
            var chk = await permission.HasPermission(61, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }

            List<AccountVM> accountVMs = new List<AccountVM>();
            var accounts = await accServiceManager.AccAccountService.GetAll();
            foreach (var account in accounts.Data)
            {
                accountVMs.Add(new AccountVM { AccAccountId = account.AccAccountId, AccAccountName = account.AccAccountName, AccAccountParentId = account.AccAccountId });
            }
          
            List<AccountVM> mainAccounts = accountVMs
                .Where(a => a.AccAccountParentId == a.AccAccountId || a.AccAccountParentId == null)
                .ToList();

            List<AccountNode> accountsWithChildren = new List<AccountNode>();
            foreach (var mainAccount in mainAccounts)
            {
                var accountData = new AccountNode
                {
                    Id = mainAccount.AccAccountId,
                    Text = mainAccount.AccAccountName,
                    Icon = "jstree-folder" // Replace with the CSS class for the desired icon
                };

                accountData.Children = await GetAccountsWithChildren(mainAccount.AccAccountId);

                accountsWithChildren.Add(accountData);
            }

            // Pass the account data to the view
            return View("tree1", accountsWithChildren);
        }
        private List<AccountTreeViewModel> BuildAccountTree(List<AccountVM> accounts, long? parentAccountId)
        {
            var tree = new List<AccountTreeViewModel>();

            var childAccounts = accounts.Where(a => a.AccAccountParentId == parentAccountId).ToList();
            foreach (var account in childAccounts)
            {
                var accountViewModel = new AccountTreeViewModel
                {
                    AccountId = account.AccAccountId,
                    AccountName = account.AccAccountName,
                    ChildAccounts = BuildAccountTree(accounts, account.AccAccountId)
                };
                tree.Add(accountViewModel);
            }

            return tree;
        }

        private async Task<List<AccountNode>> GetAccountsWithChildren(long accountId)
        {
            List<AccountVM> accountVMs = new List<AccountVM>();
            var accounts = await accServiceManager.AccAccountService.GetAll();
            foreach (var account in accounts.Data)
            {
                accountVMs.Add(new AccountVM { AccAccountId = account.AccAccountId, AccAccountName = account.AccAccountName, AccAccountParentId = account.AccAccountId });
            }
           
            List<AccountVM> childAccounts = accountVMs
                .Where(a => a.AccAccountParentId == accountId)
                .ToList();

            List<AccountNode> accountNodes = new List<AccountNode>();
            foreach (var childAccount in childAccounts)
            {
                var accountNode = new AccountNode
                {
                    Id = childAccount.AccAccountId,
                    Text = childAccount.AccAccountName,
                    Icon = "jstree-folder" // Replace with the CSS class for the desired icon
                };

                //accountNode.Children = await GetAccountsWithChildren(childAccount.AccAccountId);

                accountNodes.Add(accountNode);
            }

            return accountNodes;
        }
        private List<AccountVM> BuildHierarchy(List<AccountVM> accounts, long? parentId)
        {
            var hierarchy = new List<AccountVM>();

            var children = accounts.Where(x => x.AccAccountParentId == parentId);
            foreach (var child in children)
            {
                child.Children = BuildHierarchy(accounts, child.AccAccountId);
                hierarchy.Add(child);
            }

            return hierarchy;
        }

        [HttpGet]
        public async Task<IActionResult> GetById(long id)
        {
            if (id == 0)
            {
                return View("_Error", model: "Error, No id found");
            }
            List<AccountVM> accountVMs = new List<AccountVM>();
            var accounts = await accServiceManager.AccAccountService.GetAll();

            foreach (var account1 in accounts.Data)
            {
                accountVMs.Add(new AccountVM { AccAccountId = account1.AccAccountId, AccAccountName = account1.AccAccountName, AccAccountParentId = account1.AccAccountId });
            }
            var account = accountVMs.SingleOrDefault(d => d.AccAccountId == id);
            if (account == null)
            {
                return View("_Error", model: $"Error, no data found for the id: {id}");
            }
            return View("_EditAccount", account);
        }
       


    }
}
