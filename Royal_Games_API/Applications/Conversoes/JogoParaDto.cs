using Royal_Games_API.Domains;
using Royal_Games_API.DTOs.Produto;

namespace Royal_Games_API.Applications.Conversoes
{
    public class JogoParaDto
    {
        public static LerJogoDto ConverterParaDto(Jogo jogo)
        {
            return new LerJogoDto
            {
                JogoID = jogo.JogoID,
                Nome = jogo.Nome,
                Preco = jogo.Preco,
                Descricao = jogo.Descricao,
                StatusJogo = jogo.StatusJogo,

                GeneroIds = jogo.Genero.Select(genero => genero.GeneroID).ToList(),

                Generos = jogo.Genero.Select(genero => genero.Nome).ToList(),

                PlataformaIds = jogo.Plataforma.Select(plataforma => plataforma.PlataformaID).ToList(),

                Plataformas = jogo.Plataforma.Select(plataforma => plataforma.Nome).ToList(),

                UsuarioID = jogo.UsuarioID,
                UsuarioNome = jogo.Usuario?.Nome,
                UsuarioEmail = jogo.Usuario?.Email,

                ClassificacaoID = jogo.ClassificacaoID,
                ClassificacaoNome = jogo.Classificacao?.Nome
            };
        }
    }
}
