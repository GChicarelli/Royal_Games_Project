using Royal_Games_API.Domains;

namespace Royal_Games_API.Interfaces
{
    public interface ILogAlteracaoJogoRepository
    {
        List<Log_AlteracaoJogo> Listar();

        List<Log_AlteracaoJogo> ListarPorJogo(int JogoId);
    }
}
