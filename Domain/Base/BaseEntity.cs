namespace Base
{
    public abstract class BaseEntity<TKey>
    {
        public TKey ID { get; set; }
        public DateTime? CreationDateTime { get; set; }
        public DateTime? ModificationDateTime { get; set; }
    }

    public abstract class BaseEntity : BaseEntity<Guid>
    {

    }

}
