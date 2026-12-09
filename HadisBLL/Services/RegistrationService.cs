using AutoMapper;
using HadisBLL.ApiResluts;
using HadisBLL.ApiResluts;
using HadisBLL.Dto;
using HadisBLL.Interfaces;
using HadisDAL.Models;
using HadisDAL.Repositories;

namespace HadisBLL.Services
{


    public class RegistrationService : IRegistrationService
    {
        public IRegistrationRepository registrationRepository;
        private readonly IMapper _mapper;

        public RegistrationService(IRegistrationRepository registrationRepository, IMapper mapper)
        {
            this.registrationRepository = registrationRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse> GetAllRegistrations()
        {
            var response = new ApiResponse();
            var registrations = await registrationRepository.GetAllRegistrations();

            var registrationResponse = _mapper.Map<IEnumerable<RegistrationResponseDto>>(registrations);

            if (registrationResponse.ToList().Count == 0)
            {
                response.Status = ApiResponseCode.NoContent;
                response.Message = "No registrations found.";
            }
            else
            {
                response.Data = registrationResponse;
            }

            return response;
        }

        public async Task<ApiResponse> GetRegistrationById(int id)
        {
            var response = new ApiResponse();
            var registration = await registrationRepository.GetRegistrationById(id);

            var registrationResponse = _mapper.Map<RegistrationResponseDto>(registration);

            if (registrationResponse == null)
            {
                response.Status = ApiResponseCode.NotFound;
                response.Message = "This registration is not found.";
            }
            else
            {
                response.Data = registrationResponse;
            }

            return response;
        }

        public async Task<ApiResponse> AddRegistration(RegistrationRequestDto registrationRequestDto)
        {
            var response = new ApiResponse();

            var registration = _mapper.Map<Registration>(registrationRequestDto);
            registration.EnrolledAt = DateTime.UtcNow;

            var createdRegistration = await registrationRepository.AddRegistration(registration);
            var registrationResponse = _mapper.Map<RegistrationResponseDto>(createdRegistration);

            response.Data = registrationResponse;
            response.Status = ApiResponseCode.Created;

            return response;
        }
    }
}