namespace Logix.MVC.LogixAPIs.HR.ViewModel
{
    public class HrDisciplinaryCaseActionVM
    {
        public long Id { get; set; }

        //رقم الموظف
        public long? EmpId { get; set; }
        public string EmpCode { get; set; } 

        // اسم الموظف
        public string? EmpName { get; set; }

        //نوع المخالفة
        public string? DisciplinaryCaseName { get; set; }
        //  الاجراء المتخذ
        public string? ActionTypeName { get; set; }
        //  من تاريخ
        public string? Due_Date { get; set; }
        //مرات التكرار
        public string? NoOfRepeat { get; set; }
        //نسبة الحسم
        public string? DeductionRate { get; set; }
        //مبلغ الحسم
        public string? DeductionAmount { get; set; }


    }
}
