namespace Modeline.Entity.Abstractions;

public abstract class BaseEntity
{
    protected BaseEntity()
    {
        Id = Guid.CreateVersion7();
    }
    public Guid Id { get; set; }
    public DateOnly CreatedAt { get; set; }

}
