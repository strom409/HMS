using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Room;
using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Application.Services.Interface
{
    public interface IRoomService
    {
        Task<Pagination<RoomDetailsDto>> GetPagedAsync(int pageNumber, int pageSize,
            string sortColumn, string? direction, string? search = "", int? hotelId = null, int? catId = null);
        Task<ResponseWrapper<object>> GetByIdAsync(int id);
        Task<ResponseWrapper<object>> CreateAsync(RoomCreateDto dto, int createdBy);
        Task<ResponseWrapper<object>> UpdateAsync(int id, RoomUpdateDto dto, int createdBy);
        Task<ResponseWrapper<object>> DeleteAsync(int id, int userId);
        Task<ResponseWrapper<object>> UpdateStatusAsync(int id, RoomStatus status, int userId);
    }
}
