using SCA_Console.Data;
using SCA_Console.Mocks;

namespace SCA_Console
{
    public static class MockInit
    {
        public static void CriarMocks(ScaDBContext context)
        {
            //! Rodar "Update-Database" no PM depois de criar as migrations,
            //! aí sim rodar o código abaixo para popular o banco com os mocks
            
            /*
            if (context.Disciplinas.Any() || context.Alunos.Any() || 
                context.Professores.Any() || context.Turmas.Any() ) 
            { return; }

            context.Alunos.AddRange(GeneralMocks.GerarAlunos());
            context.Disciplinas.AddRange(GeneralMocks.GerarDisciplinas());
            context.Professores.AddRange(GeneralMocks.GerarProfessores());
            context.Turmas.AddRange(GeneralMocks.GerarTurmas());

            context.SaveChanges();
            */
        }
    }
}