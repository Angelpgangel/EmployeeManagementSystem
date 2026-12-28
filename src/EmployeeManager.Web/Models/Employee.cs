using System.ComponentModel.DataAnnotations;

namespace EmployeeManager.Web.Models;

public class Employee
{
    public int Id { get; set; }

    [Required, StringLength(100), Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Phone, StringLength(15)]
    public string? Phone { get; set; }

    [Required, StringLength(50)]
    public string Department { get; set; } = "";

    [DataType(DataType.Date), Display(Name = "Joining date")]
    public DateOnly JoiningDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}
