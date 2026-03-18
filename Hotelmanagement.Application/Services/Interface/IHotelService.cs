using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Hotel;

namespace Hotelmanagement.Application.Services.Interface
{
    public interface IHotelService
    {
        Task<Pagination<HotelDto>> GetPagedHotelsAsync(int pageNumber, int pageSize,
            string sortColumn, string? direction, string? search = "");
        Task<ResponseWrapper<object>> GetByIdAsync(int id);
        Task<ResponseWrapper<object>> CreateAsync(HotelCreateDto dto, int createdBy);
        Task<ResponseWrapper<object>> UpdateAsync(int id, HotelUpdateDto dto, int createdBy);
        Task<ResponseWrapper<object>> DeleteAsync(int id, int userId);
    }
}
