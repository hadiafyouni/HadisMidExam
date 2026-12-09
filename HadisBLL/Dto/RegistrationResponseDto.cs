using System;
using System.Collections.Generic;
using System.Text;

namespace HadisBLL.Dto
{
    public class RegistrationResponseDto
    {
        public int Id { get; set; }
        public int studentIDId { get; set; }
        public int courseIDId { get; set; }
        public int semesterIDId { get; set; }
        public DateTime EnrolledAt { get; set; }
    }
}
