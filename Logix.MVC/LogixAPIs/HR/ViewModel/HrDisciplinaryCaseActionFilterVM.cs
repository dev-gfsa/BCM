namespace Logix.MVC.LogixAPIs.HR.ViewModel
{
    public class HrDisciplinaryCaseActionFilterVM
    {
        //رقم الموظف
        public long EmpId { get; set; }
        public string? EmpCode { get; set; }
        //نوع المخالفة
        public int? DisciplinaryCaseID { get; set; }
        //  الاجراء المتخذ
        public int? ActionTypeId { get; set; }
        public int? DeptId { get; set; }
        public int? BranchId { get; set; }
        public int? LocationProjectId { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }

    }
}
