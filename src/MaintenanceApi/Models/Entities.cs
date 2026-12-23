namespace MaintenanceApi.Models;

public enum TicketStatus { Open, InProgress, OnHold, Completed, Cancelled }
public enum TicketPriority { Low, Normal, High, Urgent }

public class Property
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public ICollection<Unit> Units { get; set; } = new List<Unit>();
}

public class Unit
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property? Property { get; set; }
    public string Label { get; set; } = string.Empty;
    public ICollection<MaintenanceTicket> Tickets { get; set; } = new List<MaintenanceTicket>();
}

public class MaintenanceTicket
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public Unit? Unit { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketPriority Priority { get; set; } = TicketPriority.Normal;
    public string? AssignedTo { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedUtc { get; set; }
    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
}

public class TicketComment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public MaintenanceTicket? Ticket { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
