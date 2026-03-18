using AutoMapper;
using Hotelmanagement.Application.DTOs.Hotel;
using Hotelmanagement.Application.DTOs.Reservation;
using Hotelmanagement.Application.DTOs.Room;
using Hotelmanagement.Domain.Entities.Properties;
using Hotelmanagement.Domain.Entities.Reservations;
using Hotelmanagement.Domain.Entities.Rooms;

namespace Hotelmanagement.Application.Mapping
{
    public class HotelMappingProfile : Profile
    {
        public HotelMappingProfile()
        {
            // Hotel Entity -> DTO (Read)
            // We use ForMember to grab the Category Name from the related Category list or property
            CreateMap<Hotel, HotelDto>()
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src =>
                    src.Categories.FirstOrDefault() != null ? src.Categories.First().Name : null));

            // Hotel CreateDto -> Entity (Write)
            CreateMap<HotelCreateDto, Hotel>()
                .ForMember(dest => dest.ContactNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true))    // Default to true on create
                .ForMember(dest => dest.Categories, opt => opt.Ignore())            // Handled via logic
                .ForMember(dest => dest.Rooms, opt => opt.Ignore());

            // Hotel UpdateDto -> Entity (Write/Update)
            // This is often used with Mapper.Map(dto, existingEntity)
            CreateMap<HotelUpdateDto, Hotel>()
                .ForMember(dest => dest.ContactNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Id, opt => opt.Ignore());       // Usually ID shouldn't be mapped to prevent modification

            // Hotel Category Entity to DTO (includes a count of hotels in that category)
            CreateMap<HotelCategory, HotelCategoryDto>()
                .ForMember(dest => dest.HotelCount, opt => opt.MapFrom(src => src.Hotels.Count));
            // Hotel Category DTO to Entity
            CreateMap<HotelCategoryCreateDto, HotelCategory>();


            // Reservation mappings
            CreateMap<ReservationCreateDto, Reservation>()
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.ExpectedTotal));
            CreateMap<Reservation, ReservationReadDto>();

            // Room category mappings
            CreateMap<RoomCategory, RoomCategoryDto>()
                .ForMember(dest => dest.HotelName, opt => opt.MapFrom(src => src.Hotel != null ? src.Hotel.Name : ""));
            CreateMap<RoomCategoryCreateDto, RoomCategory>();

            // Room mappings
            CreateMap<RoomCreateDto, Room>();
            CreateMap<RoomUpdateDto, Room>().ForMember(x => x.Id, opt => opt.Ignore());
            // Room -> RoomDto
            CreateMap<Room, RoomDto>();
            // Room -> RoomDetailsDto (Flattens Category info)
            CreateMap<Room, RoomDetailsDto>()
                .IncludeBase<Room, RoomDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.CategoryDescription, opt => opt.MapFrom(src => src.Category.Description))
                .ForMember(dest => dest.BasePrice, opt => opt.MapFrom(src => src.PricePerNight));

        }
    }
}
