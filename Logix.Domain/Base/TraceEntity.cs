namespace Logix.Domain.Base
{
    public abstract class TraceEntity
    {
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public abstract class BaseTraceEntity : TraceEntity, IBaseEntity<long>
    {
        public long Id { get; set; }
    }
}
