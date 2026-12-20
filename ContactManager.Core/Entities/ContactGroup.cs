namespace ContactManager.Core.Entities;

public class ContactGroup
{
    public int ContactId { get; set; }
    public int GroupId { get; set; }
    public DateTime AssignedAtUtc { get; set; }

    public Contact Contact { get; set; } = null!;
    public Group Group { get; set; } = null!;
}
