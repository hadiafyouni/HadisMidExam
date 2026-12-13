using HadisBLL.ApiResluts;
using HadisBLL.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace HadisBLL.Interfaces
{
    public interface IRegistrationService
    {
        Task<ApiResponse> GetAllRegistrations();
        Task<ApiResponse> GetRegistrationById(int id);
        Task<ApiResponse> AddRegistration(RegistrationRequestDto registrationRequestDto);
    }
}
