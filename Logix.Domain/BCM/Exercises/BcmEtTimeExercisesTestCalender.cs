using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Excersise
{
    [Table("BCM_ET_Time_ExercisesTestCalender")]
    public partial class BcmEtTimeExercisesTestCalender
    {
        [Key]
        public long Id { get; set; }
        public string? Year { get; set; }
        public bool? Q1 { get; set; }
        public bool? Q2 { get; set; }
        public bool? Q3 { get; set; }
        public bool? Q4 { get; set; }
        public long? ExercisesTestCalenderId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }

        public long? YearId { get; set; }
    }
}
