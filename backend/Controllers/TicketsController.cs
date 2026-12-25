using System.Security.Claims;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TicketsController(ITicketService ticketService, ILogger<TicketsController> logger) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public ActionResult<IEnumerable<TicketResponse>> GetTickets() => Ok(ticketService.GetTickets());

    [HttpGet("{id:int}")]
    public ActionResult<TicketResponse> GetTicket(int id)
    {
        var ticket = ticketService.GetTicket(id);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    [Authorize(Roles = "Принимающий")]
    [HttpPost]
    public ActionResult<TicketResponse> CreateTicket([FromBody] CreateTicketRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length is < 5 or > 80)
            return BadRequest(new { message = "Тема должна быть от 5 до 80 символов." });
        if (string.IsNullOrWhiteSpace(request.Description) || request.Description.Trim().Length is < 10 or > 500)
            return BadRequest(new { message = "Описание должно быть от 10 до 500 символов." });
        if (request.EquipmentId <= 0 || !ticketService.EquipmentExists(request.EquipmentId))
            return BadRequest(new { message = "Оборудование с указанным ID не найдено." });

        try
        {
            var created = ticketService.CreateTicket(request, CurrentUserId);
            return CreatedAtAction(nameof(GetTicket), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "CreateTicket failed; equipmentId={EquipmentId}; error={ErrorType}", request.EquipmentId, ex.GetType().Name);
            return StatusCode(500, new { message = "Внутренняя ошибка сервера." });
        }
    }

    [Authorize(Roles = "Принимающий")]
    [HttpPatch("{id:int}/assignee")]
    public IActionResult AssignTicket(int id, [FromBody] UpdateAssigneeRequest request)
    {
        if (request.AssigneeUserId <= 0) return BadRequest(new { message = "Некорректный ID исполнителя." });
        try
        {
            return ticketService.AssignTicket(id, request.AssigneeUserId)
                ? Ok(new { message = "Исполнитель назначен." }) : NotFound();
        }
        catch (ArgumentException)
        {
            return BadRequest(new { message = "Пользователь не найден или не является исполнителем." });
        }
    }

    [Authorize(Roles = "Исполнитель")]
    [HttpPatch("{id:int}/status")]
    public IActionResult UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var (success, error) = ticketService.UpdateStatus(id, request.Status, CurrentUserId);
        if (success) return Ok(new { message = "Статус обновлён." });
        return error switch
        {
            "Not Found" => NotFound(),
            "Bad Request" => BadRequest(new { message = "Неверный статус." }),
            "Conflict" => Conflict(new { message = "Нельзя перевести в работу без исполнителя." }),
            "Forbidden" => Forbid(),
            _ => StatusCode(500)
        };
    }
}
