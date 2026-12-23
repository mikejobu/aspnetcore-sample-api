using MaintenanceApi.Data;
using MaintenanceApi.Dtos;
using MaintenanceApi.Models;
using MaintenanceApi.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MaintenanceApi.Tests;

public class TicketServiceTests
{
    private static AppDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(options);
        db.Properties.Add(new Property { Id = 1, Name = "Maple Court", City = "Detroit", State = "MI" });
        db.Units.Add(new Unit { Id = 1, PropertyId = 1, Label = "1A" });
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task Create_ValidUnit_CreatesOpenTicket()
    {
        using var db = NewDb();
        var service = new TicketService(db);
        var created = await service.CreateAsync(new CreateTicketRequest
        {
            UnitId = 1, Title = "Leaking faucet", Category = "Plumbing",
            Priority = TicketPriority.High
        }, CancellationToken.None);
        Assert.NotNull(created);
        Assert.Equal(TicketStatus.Open, created!.Status);
        Assert.Equal("Leaking faucet", created.Title);
    }

    [Fact]
    public async Task Create_UnknownUnit_ReturnsNull()
    {
        using var db = NewDb();
        var service = new TicketService(db);
        var created = await service.CreateAsync(
            new CreateTicketRequest { UnitId = 999, Title = "Nope" }, CancellationToken.None);
        Assert.Null(created);
    }

    [Fact]
    public async Task UpdateStatus_Completed_SetsCompletedUtc()
    {
        using var db = NewDb();
        var service = new TicketService(db);
        var created = await service.CreateAsync(
            new CreateTicketRequest { UnitId = 1, Title = "Fix heater" }, CancellationToken.None);
        var updated = await service.UpdateStatusAsync(created!.Id,
            new UpdateTicketStatusRequest { Status = TicketStatus.Completed }, CancellationToken.None);
        Assert.NotNull(updated);
        Assert.Equal(TicketStatus.Completed, updated!.Status);
        Assert.NotNull(updated.CompletedUtc);
    }

    [Fact]
    public async Task List_FiltersByStatus()
    {
        using var db = NewDb();
        var service = new TicketService(db);
        await service.CreateAsync(new CreateTicketRequest { UnitId = 1, Title = "A" }, CancellationToken.None);
        var second = await service.CreateAsync(
            new CreateTicketRequest { UnitId = 1, Title = "B" }, CancellationToken.None);
        await service.UpdateStatusAsync(second!.Id,
            new UpdateTicketStatusRequest { Status = TicketStatus.Completed }, CancellationToken.None);
        var open = await service.ListAsync(TicketStatus.Open, CancellationToken.None);
        Assert.Single(open);
        Assert.Equal("A", open[0].Title);
    }

    [Fact]
    public async Task AddComment_UnknownTicket_ReturnsNull()
    {
        using var db = NewDb();
        var service = new TicketService(db);
        var comment = await service.AddCommentAsync(999, "manager@example.com", "hi", CancellationToken.None);
        Assert.Null(comment);
    }
}
