using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.COP
{
    [Table("BCM_COP_ServiceProviderAssessmentChecklist")]
    public partial class BcmCopServiceProviderAssessmentChecklistDto
    {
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
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmCopServiceProviderAssessmentChecklistEditDto
    {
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
    }
    public partial class BcmCopServiceProviderAssessmentChecklistFilterDto
    {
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
    }

}
