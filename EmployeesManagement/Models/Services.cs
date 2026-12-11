using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models

{
    public class Service
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do serviço é obrigatório.")]
        [Display(Name = "Serviço")]
        public string Nome { get; set; } = string.Empty;

        public decimal ValorHora { get; set; }

        public bool Activo { get; set; } = true;
    }
}
