using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.Main
{
    public class SysPropertyValueDto
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [Column("Facility_ID")]
        public long? FacilityId { get; set; }
        [Column("Property_ID")]
        public long? PropertyId { get; set; }
        [Column("Property_Value")]
        public string? PropertyValue { get; set; }
    }
}
