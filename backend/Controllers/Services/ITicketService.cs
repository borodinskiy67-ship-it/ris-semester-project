using backend.Dtos;

namespace backend.Services;

public interface ITicketService
{
    IEnumerable<TicketResponse> GetTickets();
    TicketResponse? GetTicket(int id);
    bool EquipmentExists(int equipmentId);
    TicketResponse CreateTicket(CreateTicketRequest request, int createdByUserId);
    bool AssignTicket(int id, int assigneeId);
    (bool Success, string? Error) UpdateStatus(int id, string status, int currentUserId);
    string GetServiceStatus();
}
