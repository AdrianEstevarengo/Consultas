using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace AgendaConsulta.Services
{
    [Authorize]
    public class AtendimentoHub : Hub
    {
        public async Task JoinAtendentesGroup()
        {
            var perfil = Context.User.FindFirst("Perfil")?.Value;
            var userId = Context.User.Identity.Name;

            if (perfil == "Atendente")
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Atendentes");
                Console.WriteLine($"🎯 Atendente {userId} conectado ao grupo Atendentes");
            }
            else if (perfil == "Usuario")
            {
                // Adicionar usuário ao seu próprio grupo para receber notificações
                await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userId}");
                Console.WriteLine($"👤 Usuário {userId} conectado ao grupo User_{userId}");
            }
        }

        public async Task JoinUserSession(string sessaoId)
        {
            var userId = Context.User.Identity.Name;
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Sessao_{sessaoId}");
            Console.WriteLine($"📋 Usuário {userId} conectado à sessão: {sessaoId}");
        }

        public async Task LeaveUserSession(string sessaoId)
        {
            var userId = Context.User.Identity.Name;
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Sessao_{sessaoId}");
            Console.WriteLine($"📋 Usuário {userId} saiu da sessão: {sessaoId}");
        }

        // Método para testar conectividade
        public async Task TestConnection()
        {
            var userId = Context.User.Identity.Name;
            var perfil = Context.User.FindFirst("Perfil")?.Value;

            await Clients.Caller.SendAsync("TestResponse", new
            {
                userId = userId,
                perfil = perfil,
                connectionId = Context.ConnectionId,
                timestamp = DateTime.Now,
                message = "Teste de conexão bem-sucedido"
            });

            Console.WriteLine($"🧪 Teste de conexão solicitado por: {userId} ({perfil})");
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User.Identity.Name;
            var perfil = Context.User.FindFirst("Perfil")?.Value;
            var connectionId = Context.ConnectionId;

            Console.WriteLine($"🔗 Usuário conectado: {userId}, Perfil: {perfil}, ConnectionId: {connectionId}");

            // Automaticamente adicionar aos grupos baseado no perfil
            if (perfil == "Atendente")
            {
                await Groups.AddToGroupAsync(connectionId, "Atendentes");
                Console.WriteLine($"🎯 Atendente {userId} automaticamente adicionado ao grupo Atendentes");
            }
            else if (perfil == "Usuario")
            {
                await Groups.AddToGroupAsync(connectionId, $"User_{userId}");
                Console.WriteLine($"👤 Usuário {userId} automaticamente adicionado ao grupo User_{userId}");
            }

            // Enviar confirmação de conexão
            await Clients.Caller.SendAsync("ConexaoEstabelecida", new
            {
                userId = userId,
                perfil = perfil,
                connectionId = connectionId,
                timestamp = DateTime.Now,
                message = "Conexão estabelecida com sucesso"
            });

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = Context.User.Identity.Name;
            var perfil = Context.User.FindFirst("Perfil")?.Value;

            Console.WriteLine($"❌ Usuário desconectado: {userId} ({perfil})");

            if (exception != null)
            {
                Console.WriteLine($"🚨 Erro na desconexão: {exception.Message}");
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}