using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Room;

namespace Hotelmanagement.Application.Services.Interface
{
    public interface IRoomCategoryService
    {
        Task<Pagination<RoomCategoryDto>> GetPagedAsync(int pageNumber, int pageSize,
            string sortColumn, string? direction, string? search = "", int? hotelId = null);
        Task<ResponseWrapper<object>> GetByIdAsync(int id);
        Task<ResponseWrapper<object>> CreateAsync(RoomCategoryCreateDto dto, int createdBy);
        Task<ResponseWrapper<object>> UpdateAsync(int id, RoomCategoryCreateDto dto, int createdBy);
        Task<ResponseWrapper<object>> DeleteAsync(int id, int userId);
    }
}
