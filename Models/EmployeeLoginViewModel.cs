namespace EmployeeManagement.Models
{
    public class EmployeeLoginViewModel
    {

        public int EmployeeId { get; set; } 
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;
        public int Role { get; set; } 
        public string RoleName { get; set; } = string.Empty;
    }
}
