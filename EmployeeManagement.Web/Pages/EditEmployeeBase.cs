using AutoMapper;
using EmployeeManagement.Models;
using EmployeeManagement.Web.Models; // EditEmployeeModel
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorApp_EmployeeList.Services;

public class EditEmployeeBase : ComponentBase
{
    [Parameter]
    public string Id { get; set; }

    [Inject]
    public IEmployeeService EmployeeService { get; set; }

    [Inject]
    public IDepartmentService DepartmentService { get; set; }

    // ✅ Injection AutoMapper
    [Inject]
    public IMapper Mapper { get; set; }

    [Inject]
    public NavigationManager NavigationManager { get; set; }


    // 🔹 Entité (BD)
    public Employee Employee { get; set; } = new Employee();

    // 🔹 ViewModel (Formulaire)
    public EditEmployeeModel EditEmployeeModel { get; set; }
        = new EditEmployeeModel();

    public List<Department> Departments { get; set; }
        = new List<Department>();

    protected override async Task OnInitializedAsync()
    {
        // 1️⃣ Charger l'employé depuis l'API
        Employee = await EmployeeService.GetEmployee(int.Parse(Id));

        // 2️⃣ Mapper Employee ➜ EditEmployeeModel
        Mapper.Map(Employee, EditEmployeeModel);

        // 3️⃣ Charger les départements
        Departments = (await DepartmentService.GetDepartments()).ToList();
    }

    protected async Task HandleValidSubmit()
    {
        // 4️⃣ Mapper EditEmployeeModel ➜ Employee
        Mapper.Map(EditEmployeeModel, Employee);

        // 5️⃣ Update
        await EmployeeService.UpdateEmployee(Employee);

        // 6️⃣ Redirection
        NavigationManager.NavigateTo("/");
    }
    // Méthode de suppression
    protected async Task DeleteEmployeeAsync()
    {
        try
        {
            // Appel au service pour supprimer l'employé
            await EmployeeService.DeleteEmployee(EditEmployeeModel.EmployeeId);

            // Redirection vers la liste après suppression
            NavigationManager.NavigateTo("/");
        }
        catch (Exception ex)
        {
            // Optionnel : afficher un message d'erreur (tu peux ajouter une variable ErrorMessage)
            // ErrorMessage = $"Erreur lors de la suppression : {ex.Message}";
            Console.WriteLine($"Erreur suppression : {ex.Message}");
        }
    }
}
