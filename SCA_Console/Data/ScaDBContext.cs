using Microsoft.EntityFrameworkCore;
using SCA_Console.Models;

namespace SCA_Console.Data
{
    public class ScaDBContext : DbContext
    {
        public virtual DbSet<Aluno> Alunos { get; set; }
        public virtual DbSet<Disciplina> Disciplinas { get; set; }
        public virtual DbSet<Professor> Professores { get; set; }
        public virtual DbSet<Turma> Turmas { get; set; }

        /////////////////////////////////////////////////////

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Fica salvo no localdb do usuário, então não precisa de senha
            options.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=sca_infnet;Trusted_Connection=True;MultipleActiveResultSets=true"
            );
        }
    }
}
