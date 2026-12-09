using AutoMapper;
using HadisBLL.Dto;
using HadisDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HadisBLL.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Registration, RegistrationRequestDto>().ReverseMap();
            CreateMap<Registration, RegistrationResponseDto>();
        }
    }
}