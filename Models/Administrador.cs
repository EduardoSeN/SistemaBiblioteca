using System.ComponentModel.DataAnnotations;

namespace SistemaBibliotecaMvc.Models
{
    public class Administrador
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = "";

        [Required]
        public string Login { get; set; } = "";

        [Required]
        public string Senha { get; set; } = "";
    }
}
