
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using static DevExpress.Data.ODataLinq.Helpers.ODataLinqHelpers;

namespace Logix.MVCReport.Reports
{
	public class CustomDevReportController : Controller
	{
		

		public CustomDevReportController( )
		{
			
		}

		//[HttpGet]
		//public async Task<SelectList> GetUsersDdl() 
		//{
		//	var allUsers = await mainServiceManager.SysUserService.GetAll(x => x.Isdel == false && x.IsDeleted == false
		//		&& x.Enable == 1 && x.FacilityId == session.FacilityId);
		//	var users = listHelper.GetFromList<long>(allUsers.Data.Select(s => new DDListItem<long> { Name = s.UserFullname ?? "", Value = s.Id }), hasDefault: true, defaultText: "choose");
		//	return users;
		//}

		//[HttpGet]
		//public async Task<SelectList> GetGroupsDdl()
		//{
		//	var allGroups = await mainServiceManager.SysGroupService.GetAll(x => x.IsDeleted == false
		//		&& x.FacilityId == session.FacilityId);
		//	var groups = listHelper.GetFromList<int>(allGroups.Data.Select(s => new DDListItem<int> { Name = s.GroupName ?? "", Value = s.GroupId ?? 0 }), hasDefault: true, defaultText: "choose");
		//	return groups;
		//}
	}
}
