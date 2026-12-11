using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
    public class Cargos
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O cargo é obrigatório.")]
        [StringLength(100, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}