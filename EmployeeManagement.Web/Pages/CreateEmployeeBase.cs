using BlazorApp_EmployeeList.Services;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Components;

public class CreateEmployeeBase : ComponentBase
{
    [Inject] public IEmployeeService EmployeeService { get; set; }
    [Inject] public IDepartmentService DepartmentService { get; set; }
    [Inject] public NavigationManager NavigationManager { get; set; }

    public Employee Employee { get; set; } = new Employee { DepartmentId = 1, DateOfBirth = DateTime.Now, PhotoPath = "images/nophoto.jpg" };
    public List<Department> Departments { get; set; } = new List<Department>();
    public string DepartmentId { get; set; }

    protected async override Task OnInitializedAsync()
    {
        Departments = (await DepartmentService.GetDepartments()).ToList();
        DepartmentId = Employee.DepartmentId.ToString();
    }

    protected async Task HandleValidSubmit()
    {
        Employee.DepartmentId = int.Parse(DepartmentId);
        var result = await EmployeeService.CreateEmployee(Employee);
        if (result != null)
        {
            NavigationManager.NavigateTo("/");
        }
    }
}