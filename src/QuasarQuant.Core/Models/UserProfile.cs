namespace QuasarQuant.Core.Models;

public class UserProfile
{
    public Guid UserId { get; set; }
    public string displayName { get; set; } = string.Empty;
    public string timeZone { get; set; } = "UTC";
    public string preferredCurrency { get; set; } = "USD";
    public DateTime profileCreationTime { get; set; } = DateTime.UtcNow;
    public DateTime lastProfileUpdateTime { get; set; } = DateTime.UtcNow;
    
    public ApplicationUser ApplicationUser { get; set; } = null!;
}