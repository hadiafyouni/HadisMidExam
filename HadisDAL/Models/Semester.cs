using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HadisDAL.Models;

    public class Semester: BaseEntity
    {
        [Required]
        public required string SemesterName { get; set; }
        [Required]
        public int Year { get; set; }

    }

