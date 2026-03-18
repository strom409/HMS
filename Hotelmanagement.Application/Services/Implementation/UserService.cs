using AutoMapper;
using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.User;
using Hotelmanagement.Application.Helper;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Common;
using Hotelmanagement.Domain.Entities.Users;
using Hotelmanagement.Domain.Enums;
using Hotelmanagement.Domain.Repositories;
using Hotelmanagement.Domain.Repositories.Users;
using Microsoft.Extensions.Configuration;

namespace Hotelmanagement.Application.Services.Implementation
{
    public class UserService(
        IUserRepository userRepository
        , IGenericRepository<UsersDetail> userDetailRepository
        , IConfiguration configuration
        , IEmailService emailService
        , IMapper mapper) : IUserService
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IGenericRepository<UsersDetail> _userDetailRepository = userDetailRepository;
        private readonly IEmailService _emailService = emailService;
        private readonly IConfiguration _config = configuration;
        public IMapper _mapper = mapper;

        #region users
        public async Task<ResponseWrapper<object>> GetUserProfile(int userId)
        {
            try
            {
                var user = await _userRepository.GetUserDetails(userId);
                //return if user not found
                if (user == null)
                    return new ResponseWrapper<object>(null, APIMessage.RecordNotFound, false);

                var userResponse = _mapper.Map<UserResponseDto>(user); // Map to DTO
                return new ResponseWrapper<object>(userResponse, APIMessage.RecordFetched, true);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<ResponseWrapper<object>> GetUserDetailsById(int Id)
        {
            return await GetUserProfile(Id);
        }
        public async Task<ResponseWrapper<object>> GetUserDetailsByEmail(string email)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(email);

                //return if user not found
                if (user == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);
                return await GetUserProfile(user.Id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// This method is used to get user list with pagination
        /// </summary>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <param name="SortColumn"></param>
        /// <param name="SortColumnDirection"></param>
        /// <param name="Search"></param>
        /// <returns></returns>
        public async Task<Pagination<UserResponseDto>> GetUserList(int pageNo, int pageSize,
            string sortColumn, string? sortColumnDirection, string? search = "")
        {
            try
            {
                int totalRecords = await _userRepository.CountAsync(s =>
                                        s.UserRole != (int)UserRoleEnum.SuperAdmin &&
                                        (string.IsNullOrEmpty(search) || (s.FirstName + " " + s.LastName).Contains(search) || s.EmailAddress.Contains(search))
                                    );
                var records = await _userRepository.GetUserList(pageNo, pageSize,
                    sortColumn, sortColumnDirection, search);

                var responseDtos = _mapper.Map<List<UserResponseDto>>(records);
                return new Pagination<UserResponseDto>(pageNo, pageSize, totalRecords, responseDtos);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// This method is used to add new user details
        /// </summary>
        /// <param name="userModel"></param>
        /// <returns></returns>
        public async Task<ResponseWrapper<object>> AddUserDetails(UserRequestDto userModel, int createdBy)
        {
            try
            {
                var isExist = await _userRepository.GetByEmailAsync(userModel.Email);
                if (isExist != null)
                    return new ResponseWrapper<object>(APIMessage.EmailExist);

                var encryptionKey = _config["PasswordSettings:EncryptionKey"];
                string generatedSalt = PasswordUtilities.GenerateSalt();
                string password = PasswordUtilities.GenerateRandomString(10);
#pragma warning disable CS8604 // Possible null reference argument.
                string passwordHash = PasswordUtilities.HashPassword(password, generatedSalt, encryptionKey);
#pragma warning restore CS8604 // Possible null reference argument.

                // Start a new transaction
                using var transaction = await _userRepository.BeginTransactionAsync();
                try
                {
                    var userRequest = _mapper.Map<UserRequestDto, User>(userModel);
                    userRequest.PasswordSalt = generatedSalt;
                    userRequest.PasswordHash = passwordHash;
                    userRequest.IsActive = true;
                    userRequest.IsDeleted = false;
                    userRequest.CreatedBy = createdBy;
                    userRequest.CreatedDate = DateTime.Now;
                    userRequest.LastPasswordChangeDate = DateTime.Now;

                    if (!string.IsNullOrEmpty(userModel.ProfilePic))
                        userRequest.ProfilePic = userModel.ProfilePic;

                    await _userRepository.AddAsync(userRequest);

                    //Add User details
                    var userDetails = _mapper.Map<UserRequestDto, UsersDetail>(userModel);
                    userDetails.UserId = userRequest.Id;
                    userDetails.IsDeleted = false;
                    userDetails.CreatedBy = createdBy;
                    userDetails.CreatedDate = DateTime.Now;
                    await _userDetailRepository.AddAsync(userDetails);

                    // Commit the transaction
                    await transaction.CommitAsync();

                    // Send email with a temp password to new registerd user
                    await _emailService.SendNewUserMail(userRequest, password);

                    return new ResponseWrapper<object>(userRequest.Id, APIMessage.RecordInsert, true);
                }
                catch
                {
                    // Rollback the transaction if something goes wrong
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// This function is used to Update existing user details
        /// </summary>
        /// <param name="userModel"></param>
        /// <param name="updatedBy"></param>
        /// <returns></returns>
        public async Task<ResponseWrapper<object>> UpdateUserDetails(UserRequestDto userModel, int updatedBy)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userModel.UserId);
                if (user == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);

                var IsExist = await _userRepository.FirstOrDefaultAsync(x => x.Id != userModel.UserId
                                            && x.EmailAddress.ToLower().Equals(userModel.Email.ToLower())
                                            && x.IsDeleted == false);
                if (IsExist != null)
                    return new ResponseWrapper<object>(APIMessage.EmailExist);

                using var transaction = await _userRepository.BeginTransactionAsync();
                try
                {
                    user.FirstName = userModel.FirstName;
                    user.LastName = userModel.LastName;
                    user.ContactNumber = userModel.ContactNumber;
                    user.LastUpdatedBy = updatedBy;
                    user.LastUpdatedDate = DateTime.Now;
                    if (!string.IsNullOrEmpty(userModel.ProfilePic))
                        user.ProfilePic = userModel.ProfilePic;

                    await _userRepository.UpdateAsync(user);

                    //Add User details
                    var userDetails = await _userDetailRepository.FirstOrDefaultAsync(x => x.UserId == userModel.UserId && x.IsDeleted == false);
                    if (userDetails != null)
                    {
                        _mapper.Map(userModel, userDetails); // ✅ Automatically updates properties
                        userDetails.LastUpdatedBy = updatedBy;
                        userDetails.LastUpdatedDate = DateTime.Now;
                        await _userDetailRepository.AddAsync(userDetails);
                    }
                    await transaction.CommitAsync();

                    // Map the updated entity back to a UserModel for the API response (if needed)
                    var userResponseModel = await GetUserDetailsById(userModel.UserId);
                    return new ResponseWrapper<object>(userResponseModel.Data, APIMessage.RecordUpdated, true);
                }
                catch
                {
                    // Rollback the transaction if something goes wrong
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ResponseWrapper<object>> SaveUserProfileAsync(int userId, UserProfileDto profileDto)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);

                using var transaction = await _userRepository.BeginTransactionAsync();
                try
                {
                    user.FirstName = profileDto.FirstName;
                    user.LastName = profileDto.LastName;
                    user.ContactNumber = profileDto.ContactNumber;
                    user.LastUpdatedBy = userId;
                    user.LastUpdatedDate = DateTime.Now;
                    if (!string.IsNullOrEmpty(profileDto.ProfilePic))
                        user.ProfilePic = profileDto.ProfilePic;

                    await _userRepository.UpdateAsync(user);

                    //Add User details
                    var userDetails = await _userDetailRepository.FirstOrDefaultAsync(x => x.UserId == profileDto.UserId && x.IsDeleted == false);
                    if (userDetails != null)
                    {
                        userDetails.AlternativeContactNumber = profileDto.AlternativeContactNumber;
                        if (profileDto.BirthDate.HasValue)
                        {
                            userDetails.BirthDate = profileDto.BirthDate.Value;
                        }
                        userDetails.Address = profileDto.Address;

                        userDetails.LastUpdatedBy = userId;
                        userDetails.LastUpdatedDate = DateTime.Now;
                        await _userDetailRepository.AddAsync(userDetails);
                    }

                    await transaction.CommitAsync();

                    // Map the updated entity back to a UserModel for the API response (if needed)
                    var userResponseModel = await GetUserDetailsById(userId);
                    return new ResponseWrapper<object>(userResponseModel.Data, APIMessage.RecordUpdated, true);
                }
                catch
                {
                    // Rollback the transaction if something goes wrong
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// This endpoint used to delete a user
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public async Task<ResponseWrapper<object>> DeleteUser(int Id, int UserId)
        {
            try
            {
                var objDelete = await _userRepository.GetByIdAsync(Id);
                if (objDelete == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);
                if (objDelete.UserRole == (int)UserRoleEnum.Admin)
                    return new ResponseWrapper<object>("User deletion failed. This user cannot be deleted.!");

                objDelete.IsDeleted = true;
                objDelete.LastUpdatedBy = UserId;
                objDelete.LastUpdatedDate = DateTime.Now;
                await _userRepository.UpdateAsync(objDelete);

                return new ResponseWrapper<object>(null, APIMessage.RecordDeleteSuccess, true);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
