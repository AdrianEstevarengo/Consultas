using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Domain.Enums;

namespace AgendaConsulta.Services
{
    [Authorize]
    public class AtendimentoHub : Hub
    {
        /// <summary>
        /// Adiciona atendente ao grupo global de atendentes
        /// </summary>
        public async Task EntrarGrupoAtendentes()
        {
            var userId = Context.User.Identity?.Name;
            var perfil = Context.User.FindFirst("Perfil")?.Value;

            if (perfil == "Atendente")
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Atendentes");
                Console.WriteLine($"🎯 Atendente {userId} conectado ao grupo 'Atendentes'");
            }
        }

        /// <summary>
        /// Entra no grupo de uma sessão específica
        /// </summary>
        public async Task EntrarSessao(string sessaoId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Sessao_{sessaoId}");
            Console.WriteLine($"📋 Conexão {Context.ConnectionId} entrou na sessão {sessaoId}");
        }

        /// <summary>
        /// Sai do grupo de uma sessão específica
        /// </summary>
        public async Task SairSessao(string sessaoId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Sessao_{sessaoId}");
            Console.WriteLine($"📋 Conexão {Context.ConnectionId} saiu da sessão {sessaoId}");
        }

        /// <summary>
        /// Teste de conectividade
        /// </summary>
        public async Task TestarConexao()
        {
            await Clients.Caller.SendAsync("TestResponse", new
            {
                userId = Context.User.Identity?.Name,
                perfil = Context.User.FindFirst("Perfil")?.Value,
                connectionId = Context.ConnectionId,
                timestamp = DateTime.Now,
                message = "Conexão SignalR OK"
            });
        }

        /// <summary>
        /// Envia mensagem para todos do grupo, exceto o remetente
        /// </summary>
        public async Task EnviarMensagemParaGrupoExcetoRemetente(string grupo, object mensagem)
        {
            await Clients.OthersInGroup(grupo).SendAsync("MensagemRecebida", mensagem);
        }

        /// <summary>
        /// Recebe mensagem do cliente, salva no banco e envia para todos do grupo exceto o remetente
        /// </summary>
        public async Task EnviarMensagemParaSessao(Guid sessaoId, string conteudo, TipoRemetente remetente)
        {
            // Salvar mensagem no banco
            var db = Context.GetHttpContext().RequestServices.GetService(typeof(Infra.Data.Context.AgendaDbContext)) as Infra.Data.Context.AgendaDbContext;
            var mensagem = new Domain.Entities.MensagemChat
            {
                Id = Guid.NewGuid(),
                SessaoChatId = sessaoId,
                Conteudo = conteudo,
                Remetente = remetente,
                DataEnvio = DateTime.Now
            };
            await db.MenssagensChat.AddAsync(mensagem);
            await db.SaveChangesAsync();

            var mensagemData = new
            {
                id = mensagem.Id,
                conteudo = mensagem.Conteudo,
                remetente = mensagem.Remetente,
                dataEnvio = mensagem.DataEnvio,
                sessaoChatId = mensagem.SessaoChatId
            };
            // Envia para todos do grupo exceto o remetente
            await Clients.OthersInGroup($"Sessao_{sessaoId}").SendAsync("MensagemRecebida", mensagemData);
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User.Identity?.Name;
            var perfil = Context.User.FindFirst("Perfil")?.Value;

            Console.WriteLine($"🔗 Usuário conectado: {userId}, Perfil: {perfil}, ConnectionId: {Context.ConnectionId}");

            // Adiciona ao grupo de atendentes automaticamente
            if (perfil == "Atendente")
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Atendentes");
                Console.WriteLine($"🎯 Atendente {userId} adicionado automaticamente ao grupo 'Atendentes'");
            }

            await Clients.Caller.SendAsync("ConexaoEstabelecida", new
            {
                userId,
                perfil,
                connectionId = Context.ConnectionId,
                timestamp = DateTime.Now,
                message = "Conexão estabelecida com sucesso"
            });

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User.Identity?.Name;
            var perfil = Context.User.FindFirst("Perfil")?.Value;

            Console.WriteLine($"❌ Desconectado: {userId} ({perfil}), ConnId: {Context.ConnectionId}");

            if (exception != null)
            {
                Console.WriteLine($"🚨 Erro na desconexão: {exception.Message}");
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}