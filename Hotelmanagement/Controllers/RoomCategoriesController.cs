using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Room;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotelmanagement.Controllers
{
    /// <summary>
    /// This controller is responsible for handling all operations related to room categories, including retrieving a paginated list of room categories, fetching details of a specific room category, creating new room categories, updating existing room categories, and deleting room categories.
    /// It interacts with the IRoomCategoryService to perform the necessary business logic and data manipulation.
    /// </summary>
    /// <param name="service"></param>
    /// <param name="logger"></param>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RoomCategoriesController(IRoomCategoryService service,
        ILogger<RoomCategoriesController> logger) : BaseController
    {
        private readonly ILogger<RoomCategoriesController> _logger = logger;
        private readonly IRoomCategoryService _service = service;

        /// <summary>
        /// This endpoint retrieves a paginated list of room categories based on the provided filter criteria.
        /// It supports sorting, searching, and pagination to efficiently manage large datasets of room categories.
        /// The response includes metadata about the pagination and the list of room categories that match the filter criteria.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetPaginatedList([FromQuery] RoomCategoryFilterDto model)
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
                                model.SortColumn, model.SortColumnDirection, model.Search, model.HotelId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching paginated room categories");
                return StatusCode(500, "An internal error occurred while processing your request.");
            }
        }

        /// <summary>
        /// This endpoint retrieves the details of a specific room category based on the provided ID.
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
                    return BadRequest(string.Format(APIMessage.InvalidIdError, "Room Category"));
                }
                var response = await _service.GetByIdAsync(id);
                if (response.Success)
                    return Ok(response);

                return NotFound(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching Room Category with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// This endpoint creates a new room category based on the provided data in the request body.
        /// It validates the input data and returns appropriate responses based on the success or failure of the creation process.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoomCategoryCreateDto dto)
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
                var response = await _service.CreateAsync(dto, this.CurrentUserId);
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
        /// This endpoint updates an existing room category based on the provided ID and data in the request body.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] RoomCategoryCreateDto dto)
        {
            try
            {
                if (id == 0)
                {
                    return BadRequest(string.Format(APIMessage.InvalidIdError, "Room Category"));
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

                var response = await _service.UpdateAsync(id, dto, this.CurrentUserId);
                if (response.Success)
                    return Ok(response);

                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating Room Category {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// This endpoint deletes an existing room category based on the provided ID.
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
                    return BadRequest(string.Format(APIMessage.InvalidIdError, "Room Category"));
                }

                var response = await _service.DeleteAsync(id, this.CurrentUserId);
                if (response.Success)
                    return NoContent(); // 204 No Content is standard for successful deletes

                return NotFound(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting Room Category {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
