using Domain.DTOs;
using Domain.Entities;

namespace AgendaConsulta.Factories
{
    public class AtendimentoFactory
    {
        public static FilaAtendimentoDto EntityParaDto(FilaAtendimento item)
        {
            return new FilaAtendimentoDto
            {
                Id = item.Id,
                Status = item.Status.ToString(),
                UsuarioNome = item.UsuarioNome,
                MotivoSolicitacao = item.MotivoSolicitacao,
                DataSolicitacao = item.DataSolicitacao,
                SessaoChatId = item.SessaoChat?.Id,
                Mensagens = item.SessaoChat?.Mensagens?
                    .OrderBy(m => m.DataEnvio)
                    .Select(m => new MensagemChatDto
                    {
                        Conteudo = m.Conteudo,
                        Remetente = m.Remetente.ToString(),
                        DataEnvio = m.DataEnvio
                    }).ToList() ?? new List<MensagemChatDto>()
            };
        }

        public static List<FilaAtendimentoDto> ListEntityParaDtoList(IEnumerable<FilaAtendimento> fila)
        {
            return fila.Select(EntityParaDto).ToList();
        }
    }
}
