
using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.User;

namespace Hotelmanagement.Application.Services.Interface
{
    public interface IUserService
    {
        #region User
        Task<ResponseWrapper<object>> GetUserProfile(int userId);
        Task<ResponseWrapper<object>> GetUserDetailsById(int Id);
        Task<ResponseWrapper<object>> GetUserDetailsByEmail(string email);
        Task<Pagination<UserResponseDto>> GetUserList(int pageno, int pageSize,
            string SortColumn, string? SortColumnDirection, string? Search = "");
        Task<ResponseWrapper<object>> AddUserDetails(UserRequestDto userModel, int createdBy);
        Task<ResponseWrapper<object>> UpdateUserDetails(UserRequestDto userModel, int updatedBy);
        Task<ResponseWrapper<object>> SaveUserProfileAsync(int userId, UserProfileDto profileDto);
        Task<ResponseWrapper<object>> DeleteUser(int Id, int UserId);
        #endregion
    }
}
