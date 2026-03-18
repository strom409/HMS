using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Hotel;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotelmanagement.Controllers
{
    /// <summary>
    /// This controller is responsible for handling all hotel-related operations, including retrieving a list of hotels, fetching details of a specific hotel, creating new hotels, updating existing hotels, and deleting hotels.
    /// It interacts with the IHotelService to perform the necessary business logic and data manipulation.
    /// </summary>
    /// <param name="hotelService"></param>
    /// <param name="logger"></param>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class HotelController(IHotelService hotelService,
        ILogger<HotelController> logger) : BaseController
    {
        private readonly IHotelService _hotelService = hotelService;
        private readonly ILogger<HotelController> _logger = logger;

        /// <summary>
        /// This endpoint retrieves a paginated list of hotels based on the provided filter criteria,
        /// including sorting and searching capabilities.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] CommonFilterDto model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.SortColumn) || model.SortColumn == "null")
                    model.SortColumn = "id";
                if (string.IsNullOrEmpty(model.SortColumnDirection) || model.SortColumnDirection == "null")
                    model.SortColumnDirection = "desc";
                if (string.IsNullOrEmpty(model.Search) || model.Search.Equals("null", StringComparison.CurrentCultureIgnoreCase))
                    model.Search = "";

                var result = await _hotelService.GetPagedHotelsAsync(model.PageNo, model.PageSize,
                                model.SortColumn, model.SortColumnDirection, model.Search);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching paginated hotels");
                return StatusCode(500, "An internal error occurred while processing your request.");
            }
        }

        /// <summary>
        /// This endpoint retrieves the details of a specific hotel by its unique identifier (ID).
        /// If the hotel is found, it returns the hotel details; otherwise, it returns a not found response.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                if (id == 0)
                {
                    return BadRequest(string.Format(APIMessage.InvalidIdError, "Hotel"));
                }
                var response = await _hotelService.GetByIdAsync(id);

                if (response.Success)
                    return Ok(response);

                return NotFound(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching hotel with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// This endpoint creates a new hotel record based on the provided hotel details in the request body.
        /// It validates the input data and, if valid, creates the hotel and returns the ID of the newly created hotel.
        /// If there are validation errors or if the creation fails, it returns appropriate error responses.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] HotelCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Validation Failed",
                        Errors = errors.ToList()
                    });
                }
                var response = await _hotelService.CreateAsync(dto, this.CurrentUserId);
                if (response.Success)
                    return CreatedAtAction(nameof(GetById), new { id = response.Data }, response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during hotel creation");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// This endpoint updates an existing hotel record identified by its ID with the provided hotel details in the request body.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] HotelUpdateDto dto)
        {
            try
            {
                if (id == 0)
                {
                    return BadRequest(string.Format(APIMessage.InvalidIdError, "Hotel"));
                }
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Validation Failed",
                        Errors = errors.ToList()
                    });
                }

                var response = await _hotelService.UpdateAsync(id, dto, this.CurrentUserId);
                if (response.Success)
                    return Ok(response);

                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating hotel {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// This endpoint deletes an existing hotel record identified by its ID.
        /// It validates the ID and, if valid, attempts to delete the hotel.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                if (id == 0)
                {
                    return BadRequest(string.Format(APIMessage.InvalidIdError, "Hotel"));
                }

                var response = await _hotelService.DeleteAsync(id, this.CurrentUserId);
                if (response.Success)
                    return NoContent(); // 204 No Content is standard for successful deletes

                return NotFound(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting hotel {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
