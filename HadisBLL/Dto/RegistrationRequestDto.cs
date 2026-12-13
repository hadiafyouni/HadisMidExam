using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HadisBLL.Dto
{
    public class RegistrationRequestDto
    {
        [Required]
        public int studentIDId { get; set; }

        [Required]
        public int courseIDId { get; set; }

        [Required]
        public int semesterIDId { get; set; }
    }
}

