using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Room;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Common;
using Hotelmanagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotelmanagement.Controllers
{
    /// <summary>
    /// This controller manages all operations related to hotel rooms, including creating, updating, deleting, and retrieving room information.
    /// </summary>
    /// <param name="service"></param>
    /// <param name="logger"></param>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class RoomsController(IRoomService service,
        ILogger<RoomsController> logger) : BaseController
    {
        private readonly IRoomService _service = service;
        private readonly ILogger<RoomsController> _logger = logger;

        /// <summary>
        /// This endpoint retrieves a paginated list of rooms based on the provided filter criteria.
        /// It supports sorting, searching, and filtering by hotel and category.
        /// The response includes metadata about the pagination and the list of rooms that match the criteria.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] RoomFilterDto model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.SortColumn) || model.SortColumn == "null")
                    model.SortColumn = "id";
                if (string.IsNullOrEmpty(model.SortColumnDirection) || model.SortColumnDirection == "null")
                    model.SortColumnDirection = "desc";
                if (string.IsNullOrEmpty(model.Search) || model.Search.Equals("null", StringComparison.CurrentCultureIgnoreCase))
                    model.Search = "";

                var result = await _service.GetPagedAsync(model.PageNo, model.PageSize,
                                model.SortColumn, model.SortColumnDirection, model.Search,
                                model.HotelId, model.CategoryId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching paginated rooms");
                return StatusCode(500, "An internal error occurred while processing your request.");
            }
        }

        /// <summary>
        /// This endpoint retrieves the details of a specific room based on the provided ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                if (id == 0)
                {
                    return BadRequest(string.Format(APIMessage.InvalidIdError, "Room"));
                }
                var response = await _service.GetByIdAsync(id);
                if (response.Success)
                    return Ok(response);

                return NotFound(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching Room with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// This endpoint creates a new room based on the provided data.
        /// It accepts a RoomCreateDto object in the request body, which contains all necessary information to create a room, such as room number, hotel ID, category ID, price per night, setup details, and status.
        /// The endpoint returns a response indicating whether the creation was successful or if there were any errors.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoomCreateDto dto)
        {
            var response = await _service.CreateAsync(dto, 1); // Replace 1 with actual User ID
            return response.Success ? Ok(response) : BadRequest(response);
        }
        /// <summary>
        /// This endpoint updates an existing room based on the provided ID and data.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] RoomUpdateDto dto)
        {
            var response = await _service.UpdateAsync(id, dto, 1);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        /// <summary>
        /// This endpoint deletes a room based on the provided ID. It accepts the room ID as a route parameter and attempts to delete the corresponding room from the system.
        /// The endpoint returns a response indicating whether the deletion was successful or if the room was not found.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var response = await _service.DeleteAsync(id, 1);
            return response.Success ? Ok(response) : NotFound(response);
        }

        /// <summary>
        /// This endpoint updates the status of a specific room based on the provided ID and new status.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus([FromRoute] int id, [FromBody] RoomStatus status)
        {
            var response = await _service.UpdateStatusAsync(id, status, 1);
            return response.Success ? Ok(response) : BadRequest(response);
        }

    }
}
