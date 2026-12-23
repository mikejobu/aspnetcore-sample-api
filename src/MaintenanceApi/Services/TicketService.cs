using MaintenanceApi.Data;
using MaintenanceApi.Dtos;
using MaintenanceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceApi.Services;

public interface ITicketService
{
    Task<IReadOnlyList<TicketDto>> ListAsync(TicketStatus? status, CancellationToken ct);
    Task<TicketDto?> GetAsync(int id, CancellationToken ct);
    Task<TicketDto?> CreateAsync(CreateTicketRequest request, CancellationToken ct);
    Task<TicketDto?> UpdateStatusAsync(int id, UpdateTicketStatusRequest request, CancellationToken ct);
    Task<CommentDto?> AddCommentAsync(int ticketId, string author, string body, CancellationToken ct);
}

public class TicketService : ITicketService
{
    private readonly AppDbContext _db;
    public TicketService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<TicketDto>> ListAsync(TicketStatus? status, CancellationToken ct)
    {
        var query = _db.Tickets.AsNoTracking().OrderByDescending(t => t.CreatedUtc).AsQueryable();
        if (status is not null) query = query.Where(t => t.Status == status);
        var tickets = await query.ToListAsync(ct);
        return tickets.Select(TicketDto.From).ToList();
    }

    public async Task<TicketDto?> GetAsync(int id, CancellationToken ct)
    {
        var ticket = await _db.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);
        return ticket is null ? null : TicketDto.From(ticket);
    }

    public async Task<TicketDto?> CreateAsync(CreateTicketRequest request, CancellationToken ct)
    {
        if (!await _db.Units.AnyAsync(u => u.Id == request.UnitId, ct)) return null;
        var ticket = new MaintenanceTicket
        {
            UnitId = request.UnitId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Category = string.IsNullOrWhiteSpace(request.Category) ? "General" : request.Category.Trim(),
            Priority = request.Priority,
            AssignedTo = request.AssignedTo,
            CreatedUtc = DateTime.UtcNow
        };
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync(ct);
        return TicketDto.From(ticket);
    }

    public async Task<TicketDto?> UpdateStatusAsync(int id, UpdateTicketStatusRequest request, CancellationToken ct)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (ticket is null || request.Status is null) return null;
        ticket.Status = request.Status.Value;
        if (request.AssignedTo is not null) ticket.AssignedTo = request.AssignedTo;
        ticket.CompletedUtc = ticket.Status == TicketStatus.Completed ? DateTime.UtcNow : null;
        await _db.SaveChangesAsync(ct);
        return TicketDto.From(ticket);
    }

    public async Task<CommentDto?> AddCommentAsync(int ticketId, string author, string body, CancellationToken ct)
    {
        if (!await _db.Tickets.AnyAsync(t => t.Id == ticketId, ct)) return null;
        var comment = new TicketComment
        {
            TicketId = ticketId, Author = author, Body = body.Trim(), CreatedUtc = DateTime.UtcNow
        };
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync(ct);
        return new CommentDto(comment.Id, comment.TicketId, comment.Author, comment.Body, comment.CreatedUtc);
    }
}
