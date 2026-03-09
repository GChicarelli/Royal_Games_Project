using Royal_Games_API.Contexts;
using Royal_Games_API.Domains;
using Royal_Games_API.Interfaces;

namespace Royal_Games_API.Repositories
{
    public class LogAlteracaoJogoRepository : ILogAlteracaoJogoRepository
    {
        private readonly Royal_Games_APIContext _context;

        public LogAlteracaoJogoRepository(Royal_Games_APIContext context)
        {
            _context = context;
        }

        public List<Log_AlteracaoJogo> Listar()
        {
            List<Log_AlteracaoJogo> log = _context.Log_AlteracaoJogo
                .OrderByDescending(l => l.DataAlteracao)
                .ToList();

            return log;
        }

        public List<Log_AlteracaoJogo> ListarPorJogo(int JogoId)
        {
            List<Log_AlteracaoJogo> alterecoesJogo = _context.Log_AlteracaoJogo
                .Where(l => l.JogoID == JogoId)
                .OrderByDescending(l => l.DataAlteracao)
                .ToList();

            return alterecoesJogo;
        }
    }
}