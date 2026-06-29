using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.OCP
{
    [Table("BCM_COP_ServiceProviderAssessmentChecklist")]
    public partial class BcmCopServiceProviderAssessmentChecklist
    {
        [Key]
        public long Id { get; set; }

        public string? ChklistName { get; set; }

        public long? CompanyName { get; set; }

        public string? Address { get; set; }

        public string? ContactPerson { get; set; }

        public string? ContactJobTitle { get; set; }

        public string? ContactPhoneNumber { get; set; }

        public long? AutohirzedPerson { get; set; }

        public long? DepartmentId { get; set; }

        public string? AnswerdSupplierName { get; set; }

        public string? AnswerdSupplierTitile { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? SupplySate { get; set; }

        public string? Singnature { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
