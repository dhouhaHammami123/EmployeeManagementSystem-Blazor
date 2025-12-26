using EmployeeManagement.Models;
using Microsoft.AspNetCore.Components;
using BlazorApp_EmployeeList.Services;

public class EmployeeDetailsBase : ComponentBase
{
    [Parameter]
    public int id { get; set; }

    [Inject]
    public IEmployeeService EmployeeService { get; set; }

    [Inject]
    public IDepartmentService DepartmentService { get; set; }

    public List<Department> Departments { get; set; } = new();

    public Employee Employee { get; set; }

    protected override async Task OnInitializedAsync()
    {
        Employee = await EmployeeService.GetEmployee(id);
        Departments = (await DepartmentService.GetDepartments()).ToList();
    }
}
