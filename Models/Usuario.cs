using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaBibliotecaMvc.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = "";

        [Required]
        public string Email { get; set; } = "";

        public string? Telefone { get; set; }

        public ICollection<Emprestimo>? Emprestimos { get; set; }
    }
}
