using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HadisDAL.Models;

    public class Registration: BaseEntity
    {
    [Required]
    public Student studentID { get; set; }
    [Required]
    public Course courseID { get; set; }
    [Required]
    public Semester semesterID { get; set; }
    [Required]
    public RegistrationStatus Status { get; set; }
    [Required]
    public DateTimeOffset EnrolledAt { get; set; }
}

public enum RegistrationStatus
{
    Enrolled,
    Dropped
}
