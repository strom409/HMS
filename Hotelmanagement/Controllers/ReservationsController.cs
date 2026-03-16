using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotelmanagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public sealed class ReservationsController(
        IReservationService service,
        ILogger<ReservationsController> logger) : BaseController
    {
        private readonly IReservationService _service = service;
        private readonly ILogger<ReservationsController> _logger = logger;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReservationCreateDto dto, CancellationToken cancellationToken)
        {
            var created = await _service.CreateAsync(dto, cancellationToken).ConfigureAwait(false);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
        {
            var item = await _service.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            if (item is null) return NotFound();
            return Ok(item);
        }

        [HttpGet("guest/{guestId:int}")]
        public async Task<IActionResult> GetByGuest(int guestId, CancellationToken cancellationToken)
        {
            var items = await _service.GetByGuestAsync(guestId, cancellationToken).ConfigureAwait(false);
            return Ok(items);
        }

        [HttpPost("cancel/{code}")]
        public async Task<IActionResult> Cancel(string code, CancellationToken cancellationToken)
        {
            var ok = await _service.CancelAsync(code, cancellationToken).ConfigureAwait(false);
            return ok ? NoContent() : NotFound();
        }
    }
}
