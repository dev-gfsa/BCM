using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WF
{
    [Table("WF_DynamicValues")]
    public partial class WfDynamicValue
    {
        [Key]
        public Guid DynamicValueId { get; set; }
        public Guid? AttributeId { get; set; }
        [Column(TypeName = "sql_variant")]
        public object? DynamicValue { get; set; }
        [Column("App_Type_ID")]
        public long? AppTypeId { get; set; }
        [Column("Application_ID")]
        public long? ApplicationId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("ID")]
        public long Id { get; set; }
    }
}
