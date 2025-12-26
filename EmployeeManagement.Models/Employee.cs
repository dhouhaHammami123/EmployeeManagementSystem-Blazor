using System;
using System.ComponentModel.DataAnnotations;  // Pour les validations plus tard

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        [Required(ErrorMessage = "FirstName is mandatory")]  // Ajout pour validation (anticipation Partie 2)
        [MinLength(2)]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }  // Ajoute d'autres propriétés si mentionnées dans ton API
        public Gender Gender { get; set; }  // Enum Gender { Male, Female, Other }
        public int DepartmentId { get; set; }
        public string PhotoPath { get; set; } = "images/noPhoto.jpg";
    }

    public enum Gender { Male, Female, Other }
}