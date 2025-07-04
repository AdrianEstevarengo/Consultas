namespace Domain.DTOs
{
    public class FilaAtendimentoDto
    {
        public Guid Id { get; set; }
        public string Status { get; set; }
        public string UsuarioNome { get; set; }
        public string MotivoSolicitacao { get; set; }
        public DateTime DataSolicitacao { get; set; }
        public Guid? SessaoChatId { get; set; }
        public List<MensagemChatDto> Mensagens { get; set; }
    }
}
