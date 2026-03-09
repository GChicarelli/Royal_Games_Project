using Royal_Games_API.Exceptions;

namespace Royal_Games_API.Applications.Regras
{
    public class ValidacaoNome
    {
        public static void ValidarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new DomainException("Nome é obrigatório.");
            }
        }
    }
}
