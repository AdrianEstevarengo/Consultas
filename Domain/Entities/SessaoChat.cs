using Domain.Enums;

namespace Domain.Entities
{
    public class SessaoChat
    {
        public Guid Id { get; set; }
        public string UsuarioId { get; set; }
        public string? AtendenteId { get; set; }
        public StatusSessao Status { get; set; } // Bot, Fila, Atendimento, Encerrada
        public DateTime DataCriacao { get; set; }
        public DateTime? DataInicioAtendimento { get; set; }
        public DateTime? DataEncerramento { get; set; }
        public string? MotivoSolicitacao { get; set; }
        public virtual ICollection<MensagemChat>? Mensagens { get; set; }
    }
}
