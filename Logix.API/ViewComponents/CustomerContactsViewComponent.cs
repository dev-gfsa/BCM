using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.ViewComponents
{
    public class CustomerContactsViewComponent : ViewComponent
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IDDListHelper listHelper;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public CustomerContactsViewComponent(IMainServiceManager mainServiceManager, IDDListHelper listHelper,
            ISysConfigurationHelper configurationHelper, IPermissionHelper permission, ISessionHelper session
            , ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.listHelper = listHelper;
            this.configurationHelper = configurationHelper;
            this.permission = permission;
            this.session = session;
            this.localization = localization;
        }
        public async Task<IViewComponentResult> Invoke(long customerId)
        {
            try
            {
                if (customerId == 0)
                {
                    TempData.AddErrorMessage($"NoIdInUpdate");
                    return View();
                }
                var items = await mainServiceManager.SysCustomerContactService.GetAll(s => s.CusId == (int)customerId);
                if (items.Succeeded)
                {
                    return View(items.Data);
                }

                TempData.AddErrorMessage($"{items.Status.message}");
                return View();

            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"Exp in customer contact view component: {ex.Message}");
                return View();
            }
        }

        private List<int> GetItems(int objectId)
        {
            var items = new List<int>();
            return items;
            // Retrieve the items from the data source based on the objectId
            // Return a list of Item objects
        }
    }
}
