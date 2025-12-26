using BlazorApp_EmployeeList.Services;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Components;

public class DeleteEmployeeBase : ComponentBase
{
    [Parameter]
    public int id { get; set; }

    [Inject]
    public IEmployeeService EmployeeService { get; set; }

    [Inject]
    public IDepartmentService DepartmentService { get; set; }

    [Inject]
    public NavigationManager NavigationManager { get; set; }

    public Employee Employee { get; set; }
    public List<Department> Departments { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        Employee = await EmployeeService.GetEmployee(id);
        Departments = (await DepartmentService.GetDepartments()).ToList();
    }

    protected async Task DeleteClick()
    {
        await EmployeeService.DeleteEmployee(Employee.EmployeeId);
        NavigationManager.NavigateTo("/EmployeeList");
    }
}
