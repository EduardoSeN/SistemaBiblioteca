using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaBibliotecaMvc.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = "";

        public string? Descricao { get; set; }

        public ICollection<Livro>? Livros { get; set; }
    }
}
