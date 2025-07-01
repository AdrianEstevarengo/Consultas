using Domain.Enums;

namespace Domain.Entities
{
    public class MensagemChat
    {
        public Guid Id { get; set; }
        public Guid SessaoChatId { get; set; }
        public string Conteudo { get; set; }
        public TipoRemetente Remetente { get; set; } // Usuario, Bot, Atendente
        public DateTime DataEnvio { get; set; }
        public bool Visualizada { get; set; }
        public virtual SessaoChat SessaoChat { get; set; }
    }
}