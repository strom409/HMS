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
    /// This controller is responsible for handling user-related operations in the Hotel Management system.
    /// It provides endpoints for retrieving and updating user profiles, fetching user details by ID or email, managing a list of users with pagination and filtering, adding new users, updating existing users, and deleting users.
    /// The controller ensures that only authorized users can access these endpoints based on their roles (Super Admin, Admin, etc.) and includes error handling and logging for better maintainability and debugging.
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
        /// This endpoint is used to Retrieves the profile information of the currently authenticated user.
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
        /// This endpoint is used to Updates the profile information of the currently authenticated user, including handling profile picture uploads.
        /// The method validates the input, saves the profile picture if provided, and updates the user's profile information in the database.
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
        /// This endpoint is used to Retrieves user details by their unique identifier (ID).
        /// It validates the input ID, fetches the user details from the service layer, and returns the appropriate response based on whether the user was found or if there were any errors during the process.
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
        /// This endpoint is used to Retrieves user details by their email address.
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpGet("email/{email}")]
        [Authorize(Policy = "SuperAndAdminPolicy")]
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
        /// This endpoint is used to Retrieves a paginated list of users based on the provided filter criteria, including sorting and searching capabilities.
        /// It allows authorized users (Super Admin and Admin) to efficiently manage large datasets of users by providing metadata about the pagination and the list of users that match the filter criteria.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Policy = "SuperAndAdminPolicy")]
        public async Task<IActionResult> GetUserList([FromQuery] CommonFilterDto model)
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
        /// This endpoint is used to Adds a new user to the system, including handling profile picture uploads and validating the input data.
        /// </summary>
        /// <param name="userModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Policy = "SuperAndAdminPolicy")]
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
        /// This endpoint is used to Updates the details of an existing user, including handling profile picture uploads and validating the input data.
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
        /// This endpoint is used to Deletes a user from the system based on their unique identifier (ID).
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
        /// <summary>
        /// This private method is used to save the profile picture uploaded by the user. It takes an IFormFile as input, checks if the directory for storing profile images exists (and creates it if it doesn't), and then saves the resized image to the filesystem.
        /// The method returns the path of the saved profile picture, which can be stored in the user's profile information in the database.
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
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
