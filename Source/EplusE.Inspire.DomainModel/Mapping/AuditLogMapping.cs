namespace EplusE.Inspire.DomainModel.Mapping
{
    public class AuditLogMapping : EntityMappingBase<AuditLog>
    {
        public AuditLogMapping()
        {
            HasKey(x => x.Id);

            Property(x => x.UserId);
            Property(x => x.EventDateUtc);
            Property(x => x.EventType);
            Property(x => x.TableName);
            Property(x => x.RecordId);
            Property(x => x.ColumnName);
            Property(x => x.OriginalValue);
            Property(x => x.NewValue);
        }
    }
}
