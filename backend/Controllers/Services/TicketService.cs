using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TicketService(AppDbContext db) : ITicketService
{
    public IEnumerable<TicketResponse> GetTickets() =>
        db.Tickets.AsNoTracking().OrderByDescending(t => t.CreatedAt).ToList().Select(MapToResponse).ToList();

    public TicketResponse? GetTicket(int id)
    {
        var ticket = db.Tickets.AsNoTracking().FirstOrDefault(t => t.Id == id);
        return ticket is null ? null : MapToResponse(ticket);
    }

    public bool EquipmentExists(int equipmentId) => db.Equipment.Any(e => e.Id == equipmentId);

    public TicketResponse CreateTicket(CreateTicketRequest request, int createdByUserId)
    {
        var ticket = new Ticket
        {
            Number = "T-" + Guid.NewGuid().ToString("N")[..28],
            Title = request.Title.Trim(),
            EquipmentId = request.EquipmentId,
            Description = request.Description.Trim(),
            Status = "New",
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = createdByUserId
        };

        db.Tickets.Add(ticket);
        db.SaveChanges();

        ticket.Number = $"REQ-{DateTime.UtcNow.Year}-{ticket.Id:D3}";
        db.SaveChanges();
        return MapToResponse(ticket);
    }

    public bool AssignTicket(int id, int assigneeId)
    {
        var ticket = db.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket is null) return false;
        if (!db.Users.Any(u => u.Id == assigneeId && u.Role == "Исполнитель"))
            throw new ArgumentException("Пользователь-исполнитель не найден или не имеет роли исполнителя.");

        ticket.AssigneeUserId = assigneeId;
        db.SaveChanges();
        return true;
    }

    public (bool Success, string? Error) UpdateStatus(int id, string status, int currentUserId)
    {
        var ticket = db.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket is null) return (false, "Not Found");

        if (ticket.AssigneeUserId != currentUserId) return (false, "Forbidden");

        var allowedStatuses = new[] { "New", "InProgress", "Closed", "Cancelled" };
        if (!allowedStatuses.Contains(status)) return (false, "Bad Request");
        if (status == "InProgress" && ticket.AssigneeUserId is null) return (false, "Conflict");

        ticket.Status = status;
        db.SaveChanges();
        return (true, null);
    }

    public string GetServiceStatus() => "Сервис заявок работает с PostgreSQL через EF Core";

    private static TicketResponse MapToResponse(Ticket t) => new()
    {
        Id = t.Id,
        Number = t.Number,
        Title = t.Title,
        EquipmentId = t.EquipmentId,
        Description = t.Description,
        Status = t.Status,
        AssigneeUserId = t.AssigneeUserId
    };
}
