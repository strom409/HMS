using AutoMapper;
using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Room;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Common;
using Hotelmanagement.Domain.Entities.Rooms;
using Hotelmanagement.Domain.Repositories.Hotels;

namespace Hotelmanagement.Application.Services.Implementation
{
    public class RoomCategoryService(
        IRoomCategoryRepository repository,
        IMapper mapper) : IRoomCategoryService
    {
        private readonly IRoomCategoryRepository _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<Pagination<RoomCategoryDto>> GetPagedAsync(int pageNumber, int pageSize,
            string sortColumn, string? direction, string? search="", int? hotelId=null)
        {
            var (items, totalCount) = await _repository.GetAllAsync(pageNumber, pageSize, sortColumn, direction, search, hotelId);
            var dtos = _mapper.Map<List<RoomCategoryDto>>(items);

            return new Pagination<RoomCategoryDto>(pageNumber, pageSize, totalCount, dtos);
        }

        public async Task<ResponseWrapper<object>> GetByIdAsync(int id)
        {
            var entity = await _repository.GetDetailsByIdAsync(id);
            if (entity == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);

            var dtos = _mapper.Map<RoomCategoryDto>(entity);
            return new ResponseWrapper<object>(dtos, APIMessage.RecordFetched, true);
        }

        public async Task<ResponseWrapper<object>> CreateAsync(RoomCategoryCreateDto dto, int userId)
        {
            try
            {
                var entity = _mapper.Map<RoomCategory>(dto);
                entity.CreatedBy = userId;
                entity.CreatedDate = DateTime.Now;
                var response = await _repository.AddAsync(entity);

                var dtos = _mapper.Map<RoomCategoryDto>(response);
                return new ResponseWrapper<object>(dtos, APIMessage.RecordInsert, true);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<ResponseWrapper<object>> UpdateAsync(int id, RoomCategoryCreateDto dto, int createdBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);

            _mapper.Map(dto, entity);
            entity.LastUpdatedBy = createdBy;
            entity.LastUpdatedDate = DateTime.Now;
            await _repository.UpdateAsync(entity);

            var response = _mapper.Map<RoomCategoryDto>(entity);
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

    }
}
