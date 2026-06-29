namespace Logix.MVC.LogixAPIs.PM.ViewModel
{
    public class ProjectsPermissionsFilter
    {
        public long ProjectCodeFrom { get; set; } = 0;
        public long ProjectCodeTo { get; set; }=0;
        public string? ProjectName { get; set; }
        public string? DateFrom { get; set; }
        public string? DateTo { get; set; }
        public string? ProjectManagerName { get; set; }// in view Emp_Name
        public string? ProjectManagerCode { get; set; }// in view Emp_ID

    }

}
