
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/downtime-requests")]
    public class DowntimeRequestsController : ControllerBase
    {
        private readonly DowntimeRequestService _service;

        public DowntimeRequestsController(DowntimeRequestService service)
        {
            _service = service;
        }

        private static DowntimeRequestResponse ToResponse(
            DowntimeRequest request)
        {
            return new DowntimeRequestResponse
            {
                Id = request.Id,
                Number = request.Number,
                Title = request.Title,
                PumpId = request.PumpId,
                Description = request.Description,
                CreatedAt = request.CreatedAt,
                Status = request.Status,
                AssigneeUserId = request.AssigneeUserId
            };
        }

        [HttpGet]
        public async Task<ActionResult<List<DowntimeRequestResponse>>> GetAll()
        {
            var requests = await _service.GetAllAsync();

            return Ok(requests.Select(ToResponse).ToList());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DowntimeRequestResponse>> GetById(int id)
        {
            var request = await _service.GetByIdAsync(id);

            if (request == null)
                return NotFound(new { message = "Заявка не найдена." });

            return Ok(ToResponse(request));
        }

        [HttpPost]
        public async Task<ActionResult<DowntimeRequestResponse>> Create(
            [FromBody] CreateDowntimeRequest request)
        {
            var created = await _service.CreateAsync(request);
            var response = ToResponse(created);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                response);
        }

        [HttpPatch("{id}/assignee")]
        public async Task<ActionResult<DowntimeRequestResponse>> Assign(
            int id,
            [FromBody] AssignDowntimeRequest request)
        {
            var updated = await _service.AssignAsync(
                id,
                request.AssigneeUserId);

            if (updated == null)
                return NotFound(new { message = "Заявка не найдена." });

            return Ok(ToResponse(updated));
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult<DowntimeRequestResponse>> UpdateStatus(
            int id,
            [FromBody] UpdateDowntimeStatusRequest request)
        {
            var result = await _service.UpdateStatusAsync(
                id,
                request.Status);

            if (result.Request == null)
                return NotFound(new { message = "Заявка не найдена." });

            if (result.Error == "InvalidStatus")
                return BadRequest(new
                {
                    message = "Недопустимый статус заявки."
                });

            if (result.Error == "Conflict")
                return Conflict(new
                {
                    message = "Нельзя перевести заявку в работу без назначения исполнителя."
                });

            return Ok(ToResponse(result.Request));
        }
    }
}
