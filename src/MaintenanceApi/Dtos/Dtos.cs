using System.ComponentModel.DataAnnotations;
using MaintenanceApi.Models;

namespace MaintenanceApi.Dtos;

public record TicketDto(int Id, int UnitId, string Title, string Description,
    string Category, TicketStatus Status, TicketPriority Priority,
    string? AssignedTo, DateTime CreatedUtc, DateTime? CompletedUtc)
{
    public static TicketDto From(MaintenanceTicket t) => new(
        t.Id, t.UnitId, t.Title, t.Description, t.Category, t.Status,
        t.Priority, t.AssignedTo, t.CreatedUtc, t.CompletedUtc);
}

public class CreateTicketRequest
{
    [Range(1, int.MaxValue)] public int UnitId { get; set; }
    [Required, StringLength(200, MinimumLength = 3)] public string Title { get; set; } = string.Empty;
    [StringLength(4000)] public string Description { get; set; } = string.Empty;
    [StringLength(50)] public string Category { get; set; } = "General";
    public TicketPriority Priority { get; set; } = TicketPriority.Normal;
    [StringLength(100)] public string? AssignedTo { get; set; }
}

public class UpdateTicketStatusRequest
{
    [Required] public TicketStatus? Status { get; set; }
    [StringLength(100)] public string? AssignedTo { get; set; }
}

public class AddCommentRequest
{
    [Required, StringLength(2000, MinimumLength = 1)] public string Body { get; set; } = string.Empty;
}

public record CommentDto(int Id, int TicketId, string Author, string Body, DateTime CreatedUtc);

public class LoginRequest
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, StringLength(200, MinimumLength = 8)] public string Password { get; set; } = string.Empty;
}

public record LoginResponse(string AccessToken, DateTime ExpiresUtc);
