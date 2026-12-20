using ContactManager.Core.Enums;

namespace ContactManager.Core.Entities;

public class SocialProfile
{
    public int Id { get; set; }
    public int ContactId { get; set; }
    public SocialPlatform Platform { get; set; }
    public string ProfileUrl { get; set; } = string.Empty;

    public Contact Contact { get; set; } = null!;
}
