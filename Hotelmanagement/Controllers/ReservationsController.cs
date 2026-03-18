using Hotelmanagement.Application.DTOs.Reservation;
using Hotelmanagement.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotelmanagement.Controllers
{
    /// <summary>
    /// This controller manages hotel reservations, allowing clients to create, retrieve, and cancel reservations.
    /// It provides endpoints for creating a new reservation, fetching reservation details by ID or guest ID, and canceling a reservation using its unique code.
    /// </summary>
    /// <param name="service"></param>
    /// <param name="logger"></param>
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

        /// <summary>
        /// This endpoint allows clients to create a new reservation by providing the necessary details such as guest ID, room ID, check-in and check-out dates, and the expected total price.
        /// Upon successful creation, it returns the created reservation details along with a 201 Created status code.
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] ReservationCreateDto dto)
        {

            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        /// <summary>
        /// This endpoint retrieves the details of a specific reservation by its unique identifier (ID).
        /// If the reservation exists, it returns the reservation details with a 200 OK status code; otherwise, it returns a 404 Not Found status code.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get([FromRoute] int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item is null) return NotFound();
            return Ok(item);
        }

        /// <summary>
        /// This endpoint retrieves all reservations associated with a specific guest by their unique identifier (guest ID).
        /// </summary>
        /// <param name="guestId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("guest/{guestId:int}")]
        public async Task<IActionResult> GetByGuest([FromRoute] int guestId)
        {
            var items = await _service.GetByGuestAsync(guestId);
            return Ok(items);
        }

        /// <summary>
        /// This endpoint allows clients to cancel an existing reservation using its unique code.
        /// If the cancellation is successful, it returns a 204 No Content status code; if the reservation is not found, it returns a 404 Not Found status code.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost("cancel/{code}")]
        [AllowAnonymous]
        public async Task<IActionResult> Cancel([FromRoute] string code)
        {
            var ok = await _service.CancelAsync(code);
            return ok ? NoContent() : NotFound();
        }
    }
}
