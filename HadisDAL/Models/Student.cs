using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


namespace HadisDAL.Models;

    public class Student: BaseEntity
    {
    [Required]
    public string Fname { get; set; }
    [Required]
    public string Lname { get; set; }

}

