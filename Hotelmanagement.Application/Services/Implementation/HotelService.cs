using AutoMapper;
using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Hotel;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Common;
using Hotelmanagement.Domain.Entities.Properties;
using Hotelmanagement.Domain.Repositories.Hotels;

namespace Hotelmanagement.Application.Services.Implementation
{
    public class HotelService(IHotelRepository repository,
        IMapper mapper) : IHotelService
    {
        private readonly IHotelRepository _repository = repository;
        private readonly IMapper _mapper = mapper;


        public async Task<Pagination<HotelDto>> GetPagedHotelsAsync(int pageNumber, int pageSize,
            string sortColumn, string? direction, string? search = "")
        {
            var (hotels, totalCount) = await _repository.GetAllAsync(pageNumber, pageSize, sortColumn, direction, search);
            var dtos = _mapper.Map<List<HotelDto>>(hotels);

            return new Pagination<HotelDto>(pageNumber, pageSize, totalCount, dtos);
        }
        public async Task<ResponseWrapper<object>> GetByIdAsync(int id)
        {
            var hotel = await _repository.GetDetailsByIdAsync(id);
            if (hotel == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);

            var dtos = _mapper.Map<HotelDto>(hotel);
            return new ResponseWrapper<object>(dtos, APIMessage.RecordFetched, true);
        }
        public async Task<ResponseWrapper<object>> CreateAsync(HotelCreateDto dto, int createdBy)
        {
            // Auto-generate code if not provided or to override manual entry
            dto.Code = await _repository.GenerateHotelCodeAsync(dto.City ?? "GEN");

            var hotel = _mapper.Map<Hotel>(dto);
            hotel.CreatedBy = createdBy;
            hotel.CreatedDate = DateTime.Now;
            var response = await _repository.AddAsync(hotel);

            var dtos = _mapper.Map<HotelDto>(response);
            return new ResponseWrapper<object>(dtos, APIMessage.RecordInsert, true);
        }

        public async Task<ResponseWrapper<object>> UpdateAsync(int id, HotelUpdateDto dto, int createdBy)
        {
            var hotel = await _repository.GetByIdAsync(id);
            if (hotel == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);

            _mapper.Map(dto, hotel);
            hotel.LastUpdatedBy = createdBy;
            hotel.LastUpdatedDate = DateTime.Now;
            await _repository.UpdateAsync(hotel);

            var response = _mapper.Map<HotelDto>(hotel);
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
