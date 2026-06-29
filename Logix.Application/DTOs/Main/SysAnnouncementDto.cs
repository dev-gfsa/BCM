using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class SysAnnouncementFilterDto
    {
        public bool? IsActive { get; set; }
        public string? Subject { get; set; }
        public int? Type { get; set; }
        public int? LocationId { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public long? BranchId { get; set; }
        public int? DeptLocationId { get; set; }
        public int? DeptId { get; set; }
    }

    public class SysAnnouncementDto
    {
        public long Id { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("type", "Common")]
        public int? Type { get; set; }
        [CustomRequired]
        [CustomDisplay("Subject", "Main")]
        public string? Subject { get; set; }
        [CustomDisplay("Content", "Main")]
        public string? Detailes { get; set; }
        [CustomDisplay("attachments", "Common")]
        public string? AttachFile { get; set; }

        public bool IsDeleted { get; set; } = false;
        [CustomDisplay("Status", "Main")]
        public bool? IsActive { get; set; }

        [CustomDisplay("AppearancePlace", "Main")]
        public int? LocationId { get; set; }
        [CustomDisplay("Language", "Main")]
        public int? Language { get; set; }
        //[CustomDateRequired]
        [CustomRequired]
        [StringLength(10)]
        [CustomDisplay("FromDate", "Common")]
        public string? StartDate { get; set; }

        [CustomRequired]
        [StringLength(10)]
        [CustomDisplay("ToDate", "Common")]
        public string? EndDate { get; set; }

        [CustomDisplay("branch", "Common")]
        public long? BranchId { get; set; }

        [CustomDisplay("DeptSec", "Hr")]
        public int? DeptId { get; set; }

        [CustomDisplay("LocationProject", "Hr")]
        public int? DeptLocationId { get; set; }
        //public long? FacilityId { get; set; }

        //[SkipDefaultDecimalValidation]
        //[RegularExpression(@"^[-+]?[0-9]*\.?[0-9]+$", ErrorMessage = "The value '{0}' is not valid for this credit.")]
        //[ModelBinder(typeof(CustomDecimalModelBinder))]
        //[ValidateNever]
        //[DataType(DataType.Text)]
        //private decimal _credit { get; set; }   

        /*public string Credit { get { return _credit.ToString(); } 
            set{
                _credit = decimal.Parse(value, CultureInfo.CurrentCulture );
                Credit = value;
            }
            }*/
        //[RegularExpression(@"^-?\d+(\.\d+)?$", ErrorMessage = "Invalid decimal value")]

        //[CustomDisplay("Amount", "Acc")]
        //[CustomRequired]
        //public decimal Credit { get; set; } //= string.Empty;

    }

    public class SysAnnouncementEditDto
    {
        public long Id { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("type", "Common")]
        public int? Type { get; set; }

        [CustomRequired]
        [StringLength(10)]
        [CustomDisplay("FromDate", "Common")]
        public string? StartDate { get; set; }

        [CustomRequired]
        [StringLength(10)]
        [CustomDisplay("ToDate", "Common")]
        public string? EndDate { get; set; }

        [CustomDisplay("branch", "Common")]
        public long? BranchId { get; set; }
        [CustomRequired]
        [CustomDisplay("Subject", "Main")]
        public string? Subject { get; set; }

        [CustomDisplay("AppearancePlace", "Main")]
        public int? LocationId { get; set; }

        [CustomDisplay("DeptSec", "Hr")]
        public int? DeptId { get; set; }

        [CustomDisplay("LocationProject", "Hr")]
        public int? DeptLocationId { get; set; }

        [CustomDisplay("Status", "Main")]
        public bool? IsActive { get; set; }

        [CustomDisplay("Language", "Main")]
        public int? Language { get; set; }

        [CustomDisplay("Content", "Main")]
        public string? Detailes { get; set; }

        [CustomDisplay("attachments", "Common")]
        public string? AttachFile { get; set; }
        //public bool IsDeleted { get; set; } = false;        
    }
}
