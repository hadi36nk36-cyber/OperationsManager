namespace OperationsManager.Api.Application.DTOs.Employee;

public class EmployeeDto
{
    public int Id { get; set; }
    public string PersonnelCode { get; set; }
    public string NationalCode { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; } 
    public string PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateOnly HireDate { get; set; }
    public int EmploymentType { get; set; }
    public decimal LeaveBalance { get; set; }
    public int DepartmentId { get; set; }
    public int PositionId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }      
    public DateTime? UpdatedAt { get; set; }      
}