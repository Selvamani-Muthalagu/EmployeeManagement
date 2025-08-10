using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Entity;

public partial class Employee
{
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "FirstName is required.")]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = "LastName is required.")]
    public string? LastName { get; set; }


    [Required(ErrorMessage = "Email is required.")]
    public string? Email { get; set; }


    [Required(ErrorMessage = "Phone is required.")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Department is required.")]
    public string? Department { get; set; }

    [Required(ErrorMessage = "Designation is required.")]
    public string? Designation { get; set; }

    [Required(ErrorMessage = "DateOfJoining is required.")]
    public DateTime? DateOfJoining { get; set; }

    public virtual ICollection<Userlogin> Userlogins { get; set; } = new List<Userlogin>();


}
