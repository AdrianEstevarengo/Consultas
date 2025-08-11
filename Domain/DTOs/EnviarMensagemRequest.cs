using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    public class EnviarMensagemRequest
    {
        public Guid SessaoId { get; set; }
        public string Conteudo { get; set; }
        public TipoRemetente Remetente { get; set; }
    }
}
