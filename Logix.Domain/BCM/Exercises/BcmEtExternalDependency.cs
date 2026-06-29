using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{

    [Table("BCM_ET_ExternalDependencies")]
    public partial class BcmEtExternalDependency
    {
        [Key]
        public long Id { get; set; }
        public long? BcmEmpId { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? TypeofService { get; set; }
        public long? SimTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }

        public string? Name { get; set; }

    }
}
