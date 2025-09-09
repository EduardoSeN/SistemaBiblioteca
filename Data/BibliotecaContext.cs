using Microsoft.EntityFrameworkCore;
using SistemaBibliotecaMvc.Models;

namespace SistemaBibliotecaMvc.Data
{
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options) { }

        public DbSet<Livro> Livros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Administrador> Administradores { get; set; }
    }
}
