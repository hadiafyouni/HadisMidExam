using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HadisDAL.Models;

    public class Course: BaseEntity
    {
      [Required]
      public string CourseName { get; set; }
      public TimeOnly StartTime { get; set; }
      public TimeOnly EndTime { get; set; }


}

