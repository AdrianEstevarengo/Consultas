using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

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