using Microsoft.AspNetCore.Identity;

namespace SpendLedger.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = default!;
    public string PreferredCurrency { get; set; } = "INR";
    public string TimeZone { get; set; } = "Asia/Kolkata";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
