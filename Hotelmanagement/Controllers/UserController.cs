using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.User;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Common;
using Hotelmanagement.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hotelmanagement.Controllers
{
    /// <summary>
    /// This endpoint provides User related endpoints.
    /// </summary>
    /// <param name="userService"></param>
    /// <param name="webHostEnvironment"></param>
    /// <param name="logger"></param>
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ApiController]
    [Authorize(policy: "AllRoles")]
    public class UserController(IUserService userService,
        IWebHostEnvironment webHostEnvironment,
        ILogger<UserController> logger) : BaseController
    {
        private readonly ILogger<UserController> _logger = logger;
        private readonly IUserService _userService = userService;
        private readonly IWebHostEnvironment hostingEnvironment = webHostEnvironment;

        /// <summary>
        /// Get current user profile details
        /// </summary>
        /// <returns></returns>
        [HttpGet("profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null) return Unauthorized();

                int userId = int.Parse(userIdClaim.Value); // Assuming userId is an integer
                var result = await _userService.GetUserProfile(userId);
                if (result.Success) return Ok(result);
                else return NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the request.");
                throw;
            }
        }
        /// <summary>
        /// This endpoint is used to Updates user profile.
        /// </summary>
        /// <param name="profileDto"></param>
        /// <returns></returns>
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromForm] UserProfileDto profileDto)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null) return Unauthorized();

                // Check for profile picture
                if (Request.Form.Files.Count > 0)
                {
                    IFormFile filesData = Request.Form.Files[0];
                    if (filesData == null || filesData.Length == 0) return BadRequest();

                    // Set the ProfilePic property in userModel
                    profileDto.ProfilePic = await SaveProfilePic(filesData);
                }

                int userId = int.Parse(userIdClaim.Value); // Assuming userId is an integer
                var result = await _userService.SaveUserProfileAsync(userId, profileDto);
                if (!result.Success)
                {
                    return NotFound(new { message = "User not found." });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the request.");
                throw;
            }
        }

        /// <summary>
        /// This endpoint is used to Retrieves user details by user ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserDetailsById([FromRoute] int id)
        {
            try
            {
                if (id == 0)
                {
                    return BadRequest(string.Format(APIMessage.InvalidIdError, "User"));
                }
                var result = await _userService.GetUserDetailsById(id);
                if (result.Success) return Ok(result);
                else return NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the request.");
                throw;
            }
        }

        /// <summary>
        /// This endpoint is used to Retrieves user details by email.
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpGet("email/{email}")]
        [Authorize(Policy = "AdminHRUserPolicy")]
        public async Task<IActionResult> GetUserDetailsByEmail([FromRoute] string email)
        {
            try
            {
                var result = await _userService.GetUserDetailsByEmail(email);
                if (result.Success) return Ok(result);
                else return NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the request.");
                throw;
            }
        }

        /// <summary>
        /// This endpoint is used to Retrieves a paginated list of users with sorting and search functionality.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Policy = "AdminHRPolicy")]
        public async Task<IActionResult> GetUserList([FromQuery] CommonFilterModel model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.SortColumn) || model.SortColumn == "null")
                    model.SortColumn = "id";
                if (string.IsNullOrEmpty(model.SortColumnDirection) || model.SortColumnDirection == "null")
                    model.SortColumnDirection = "desc"; 
                if (string.IsNullOrEmpty(model.Search) || model.Search.Equals("null", StringComparison.CurrentCultureIgnoreCase))
                    model.Search = "";

                var userList = await _userService.GetUserList(model.PageNo, model.PageSize,
                                model.SortColumn, model.SortColumnDirection, model.Search);
                return Ok(userList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the request.");
                throw;
            }
        }

        /// <summary>
        /// This endpoint is used to Adds a new user.
        /// </summary>
        /// <param name="userModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Policy = "AdminHRPolicy")]
        public async Task<IActionResult> AddUserDetails([FromForm] UserRequestDto userModel)
        {
            try
            {
                if (!ModelState.IsValid) // Validate the request body
                {
                    return BadRequest(ModelState);
                }

                // Check for profile picture
                if (Request.Form.Files.Count > 0)
                {                   
                    var files = Request.Form.Files;
                    foreach (var file in files)
                    {
                        IFormFile filesData = file;
                        if (filesData == null || filesData.Length == 0) return BadRequest();

                        // Set the ProfilePic property in userModel
                        userModel.ProfilePic = await SaveProfilePic(filesData);
                    }
                }
               
                var result = await _userService.AddUserDetails(userModel, this.CurrentUserId);
                if (result.Success) 
                    return CreatedAtAction(nameof(GetUserDetailsById), new { id = result.Data }, result.Data);
                else if (!result.Success && result.Message == APIMessage.EmailExist) 
                    return Conflict(result.Message);
                else return BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the request.");
                throw;
            }
        }

        /// <summary>
        /// This endpoint is used to Updates an existing user's details.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userModel"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserDetails([FromRoute] int id,
            [FromBody] UserRequestDto userModel)
        {
            try
            {
                if (id == 0)
                {
                    return BadRequest(string.Format(APIMessage.InvalidIdError, "User"));
                }
                if (id != userModel.UserId) // Ensure the ID in the URL matches the ID in the body
                {
                    return BadRequest("ID mismatch");
                }

                if (!ModelState.IsValid) // Validate the request body
                {
                    return BadRequest(ModelState);
                }

                // Check for profile picture
                if (Request.Form.Files.Count > 0)
                {
                    var files = Request.Form.Files;
                    foreach (var file in files)
                    {
                        IFormFile filesData = file;
                        if (filesData == null || filesData.Length == 0) return BadRequest();

                        // Set the ProfilePic property in userModel
                        userModel.ProfilePic = await SaveProfilePic(filesData);
                    }
                }

                var result = await _userService.UpdateUserDetails(userModel, this.CurrentUserId);
                if (result.Success) return Ok(result);
                else if (!result.Success && result.Message == APIMessage.EmailExist) return Conflict(result.Message);
                else return BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the request.");
                throw;
            }
        }

        /// <summary>
        /// This endpoint is used to Deletes a user by ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminPolicy")]
        public async Task<IActionResult> DeleteUser([FromRoute] int id)
        {
            try
            {
                if (id == 0)
                {
                    return BadRequest(string.Format(APIMessage.InvalidIdError, "User"));
                }
                var result = await _userService.DeleteUser(id, this.CurrentUserId);
                if (result.Success) return Ok(result);
                else return BadRequest(result.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the request.");
                throw;
            }
        }

        #region Private
        private async Task<string> SaveProfilePic(IFormFile file)
        {
            var path = Path.Combine(hostingEnvironment.WebRootPath, "ProfileImage");
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            // Save the profile picture into filesystem
            var profilePicPath = await file.SaveResizedImageAsync(path);
            return profilePicPath;
        }
        #endregion
    }
}
