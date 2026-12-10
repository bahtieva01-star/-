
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
                AssigneeUserId = request.AssigneeId
            };
        }

        [HttpGet]
        public ActionResult<List<DowntimeRequestResponse>> GetAll()
        {
            var requests = _service.GetAll()
                .Select(ToResponse)
                .ToList();

            return Ok(requests);
        }

        [HttpGet("{id}")]
        public ActionResult<DowntimeRequestResponse> GetById(int id)
        {
            var request = _service.GetById(id);

            if (request == null)
                return NotFound(new { message = "Заявка не найдена." });

            return Ok(ToResponse(request));
        }

        [HttpPost]
        public ActionResult<DowntimeRequestResponse> Create(
            [FromBody] CreateDowntimeRequest request)
        {
            var created = _service.Create(request);
            var response = ToResponse(created);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                response);
        }

        [HttpPatch("{id}/assignee")]
        public ActionResult<DowntimeRequestResponse> Assign(
            int id,
            [FromBody] AssignDowntimeRequest request)
        {
            var updated = _service.Assign(id, request.AssigneeUserId);

            if (updated == null)
                return NotFound(new { message = "Заявка не найдена." });

            return Ok(ToResponse(updated));
        }

        [HttpPatch("{id}/status")]
        public ActionResult<DowntimeRequestResponse> UpdateStatus(
            int id,
            [FromBody] UpdateDowntimeStatusRequest request)
        {
            var updated = _service.UpdateStatus(
                id,
                request.Status,
                out string? error);

            if (updated == null)
                return NotFound(new { message = "Заявка не найдена." });

            if (error == "InvalidStatus")
                return BadRequest(new { message = "Недопустимый статус заявки." });

            if (error == "Conflict")
                return Conflict(new
                {
                    message = "Нельзя перевести заявку в работу без назначения исполнителя."
                });

            return Ok(ToResponse(updated));
        }
    }
}
