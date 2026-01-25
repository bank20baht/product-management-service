
using System.Diagnostics.CodeAnalysis;

namespace Shared.Entity;

[ExcludeFromCodeCoverage]
public class LogEntry
{
    public string message { get; set; } = string.Empty;
    public string? user_action { get; set; }
    public string? exception { get; set; }
    public Guid? request_id { get; set; }
    public bool is_success { get; set; }
    public string? method { get; set; }
    public string? log_level { get; set; }
    public string? request_data { get; set; }
    public string? response_data { get; set; }
    public string? username { get; set; }
    public DateTimeOffset? created_at_offset { get; set; }
}
