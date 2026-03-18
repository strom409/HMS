using AutoMapper;
using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Hotel;
using Hotelmanagement.Application.DTOs.Room;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Common;
using Hotelmanagement.Domain.Entities.Rooms;
using Hotelmanagement.Domain.Enums;
using Hotelmanagement.Domain.Repositories.Hotels;

namespace Hotelmanagement.Application.Services.Implementation
{
    public class RoomService(IRoomRepository repository, IMapper mapper) : IRoomService
    {
        private readonly IRoomRepository _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<Pagination<RoomDetailsDto>> GetPagedAsync(int pageNumber, int pageSize,
            string sortColumn, string? direction, string? search = "", int? hotelId=null, int? catId = null)
        {
            var (items, totalCount) = await _repository.GetAllAsync(pageNumber, pageSize, sortColumn, direction, search, hotelId, catId);
            var dtos = _mapper.Map<List<RoomDetailsDto>>(items);
            return new Pagination<RoomDetailsDto>(pageNumber, pageSize, totalCount, dtos);
        }
        public async Task<ResponseWrapper<object>> GetByIdAsync(int id)
        {
            var entity = await _repository.GetRoomByIdAsync(id);
            if (entity == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);

            var dtos = _mapper.Map<HotelDto>(entity);
            return new ResponseWrapper<object>(dtos, APIMessage.RecordFetched, true);
        }

        public async Task<ResponseWrapper<object>> CreateAsync(RoomCreateDto dto, int createdBy)
        {
            // Business Rule: Check for duplicate room number in the same hotel
            if (await _repository.IsRoomNumberDuplicateAsync(dto.HotelId, dto.RoomNumber))
            {
                return new ResponseWrapper<object>(null, $"Room {dto.RoomNumber} already exists in this hotel.", false);
            }

            var entity = _mapper.Map<Room>(dto);
            entity.CreatedBy = createdBy;
            entity.CreatedDate = DateTime.Now;
            var response = await _repository.AddAsync(entity);

            var dtos = _mapper.Map<HotelDto>(response);
            return new ResponseWrapper<object>(dtos, APIMessage.RecordInsert, true);
        }
        public async Task<ResponseWrapper<object>> UpdateAsync(int id, RoomUpdateDto dto, int createdBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);

            // Business Rule: Check if the new room number conflicts with another room in the same hotel
            if (await _repository.IsRoomNumberDuplicateAsync(dto.HotelId, dto.RoomNumber, id))
            {
                return new ResponseWrapper<object>($"Room {dto.RoomNumber} is already assigned to another room in this hotel.");
            }

            _mapper.Map(dto, entity);
            entity.LastUpdatedBy = createdBy;
            entity.LastUpdatedDate = DateTime.Now;
            await _repository.UpdateAsync(entity);

            var response = _mapper.Map<HotelDto>(entity);
            return new ResponseWrapper<object>(response, APIMessage.PasswordUpdated, true);
        }
        public async Task<ResponseWrapper<object>> DeleteAsync(int id, int userId)
        {
            try
            {
                var objDelete = await _repository.GetByIdAsync(id);
                if (objDelete == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);

                objDelete.IsDeleted = true;
                objDelete.LastUpdatedBy = userId;
                objDelete.LastUpdatedDate = DateTime.Now;
                await _repository.UpdateAsync(objDelete);

                return new ResponseWrapper<object>(null, APIMessage.RecordDeleteSuccess, true);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<ResponseWrapper<object>> UpdateStatusAsync(int id, RoomStatus status, int userId)
        {
            var success = await _repository.UpdateStatusAsync(id, status);
            return success
                ? new ResponseWrapper<object>(true, $"Room status updated to {status}", true)
                : new ResponseWrapper<object>("Room not found");

            ;
            ;
        }
    }
}
