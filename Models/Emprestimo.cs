using System;
using System.ComponentModel.DataAnnotations;

namespace SistemaBibliotecaMvc.Models
{
    public class Emprestimo
    {
        public int Id { get; set; }

        public DateTime DataEmprestimo { get; set; }
        public DateTime DataDevolucaoPrevista { get; set; }
        public DateTime? DataDevolucaoReal { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public int LivroId { get; set; }
        public Livro? Livro { get; set; }
    }
}
