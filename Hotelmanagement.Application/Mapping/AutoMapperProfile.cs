using AutoMapper;
using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.User;
using Hotelmanagement.Domain.Entities;
using HRMS.BLL.Models.User;

namespace Hotelmanagement.Application.Mapping
{
    public sealed class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // UserRole mappings
            CreateMap<UserRole, UserRoleDto>()
               .ReverseMap()
               .ForMember(dest => dest.Users, opt => opt.Ignore());         // Ignore navigation property

            // User details mappings
            CreateMap<UsersDetail, UserRequestDto>();
            CreateMap<UsersDetail, UserResponseDto>(); // Map UserDetails properties to UserResponseDto

            // user request mapping 
            CreateMap<UserRequestDto, UsersDetail>()
            .ForMember(dest => dest.UserId, opt => opt.Ignore())            // Keep existing UserId
            .ForMember(dest => dest.LastUpdatedBy, opt => opt.Ignore())     // Prevent overwriting
            .ForMember(dest => dest.LastUpdatedDate, opt => opt.Ignore())   // Prevent overwriting
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());        // Prevent accidental deletion

            // User mappings
            CreateMap<User, UserRequestDto>()
             .ReverseMap() // Allows mapping from UserRequestDto to User
             .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore())     // Ignore existing password salt
             .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())     // Ignore existing password hash
             .ForMember(dest => dest.LastPasswordChangeDate, opt => opt.Ignore())
             .ForMember(dest => dest.ResetToken, opt => opt.Ignore())
             .ForMember(dest => dest.ResetTokenExpires, opt => opt.Ignore())
             .ForMember(dest => dest.FailedLoginAttempts, opt => opt.Ignore())
             .ForMember(dest => dest.IsLockedOut, opt => opt.Ignore())
             .ForMember(dest => dest.ProfilePic, opt => opt.Condition(src => !string.IsNullOrEmpty(src.ProfilePic))); // Update profile pic only if provided
            //CreateMap<User, UserResponseDto>();
            CreateMap<User, UserResponseDto>()
               .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
               .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
               .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.EmailAddress))
               .ForMember(dest => dest.UserRole, opt => opt.MapFrom(src => src.UserRoleType.RoleName))
               .ForMember(dest => dest.ContactNumber, opt => opt.MapFrom(src => src.ContactNumber))
               .ForMember(dest => dest.AlternativeContactNumber, opt => opt.MapFrom(src => src.UsersDetails.AlternativeContactNumber))
               .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.UsersDetails.Gender))
               .ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.UsersDetails.BirthDate))
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.UsersDetails.Address))
               .ForMember(dest => dest.ProfilePic, opt => opt.MapFrom(src => src.ProfilePic))
               .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
               .ForMember(dest => dest.IsVerified, opt => opt.MapFrom(src => src.IsVerified));

            
            CreateMap<ReservationCreateDto, Reservation>()
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.ExpectedTotal));

            CreateMap<Reservation, ReservationReadDto>();
            CreateMap<Hotel, HotelDto>();
            CreateMap<Room, RoomDto>();
        }
    }
}
