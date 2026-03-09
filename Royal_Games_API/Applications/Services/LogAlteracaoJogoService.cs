using Royal_Games_API.Domains;
using Royal_Games_API.DTOs.LogJogoDto;
using Royal_Games_API.Interfaces;

namespace Royal_Games_API.Applications.Services
{
    public class LogAlteracaoJogoService
    {
        private readonly ILogAlteracaoJogoRepository _repository;

        public LogAlteracaoJogoService(ILogAlteracaoJogoRepository repository)
        {
            _repository = repository;
        }

        public List<LerLogJogoDto> Listar()
        {
            List<Log_AlteracaoJogo> logs = _repository.Listar();

            List<LerLogJogoDto> listaLogJogo = logs.Select(l => new LerLogJogoDto
            {
                LogID = l.Log_AlteracaoJogoID,
                JogoID = l.JogoID,
                NomeAnterior = l.NomeAnterior,
                PrecoAnterior = l.PrecoAnterior,
                DataAlteracao = l.DataAlteracao
            }).ToList();

            return listaLogJogo;
        }

        public List<LerLogJogoDto> ListarPorJogo(int JogoId)
        {
            List<Log_AlteracaoJogo> logs = _repository.ListarPorJogo(JogoId);

            List<LerLogJogoDto> listaLogJogo = logs.Select(l => new LerLogJogoDto
            {
                LogID = l.Log_AlteracaoJogoID,
                JogoID = l.JogoID,
                NomeAnterior = l.NomeAnterior,
                PrecoAnterior = l.PrecoAnterior,
                DataAlteracao = l.DataAlteracao
            }).ToList();

            return listaLogJogo;
        }
    }
}