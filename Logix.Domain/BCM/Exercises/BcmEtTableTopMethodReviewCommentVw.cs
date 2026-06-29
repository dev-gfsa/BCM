using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtTableTopMethodReviewCommentVw
    {
        public long Id { get; set; }
        public long? BcmEmpid { get; set; }
        [Column("Employee_Name")]
        public string? EmployeeName { get; set; }
        public long? Designation { get; set; }
        [Column("Designation_Name")]
        public string? DesignationName { get; set; }
        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        public long? TopTestMethodId { get; set; }
        [Column("Function_Name")]
        public string? FunctionName { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
