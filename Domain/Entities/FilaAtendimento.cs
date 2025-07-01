using Domain.Enums;

namespace Domain.Entities
{
    public class FilaAtendimento
    {
        public Guid Id { get; set; }
        public Guid SessaoChatId { get; set; }
        public string UsuarioNome { get; set; }
        public string MotivoSolicitacao { get; set; }
        public DateTime DataSolicitacao { get; set; }
        public StatusFila Status { get; set; } // Aguardando, EmAtendimento, Concluida
        public virtual SessaoChat SessaoChat { get; set; }
    }
}
