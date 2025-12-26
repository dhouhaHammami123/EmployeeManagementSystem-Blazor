using EmployeeManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IDepartmentService
{
    Task<IEnumerable<Department>> GetDepartments();
}