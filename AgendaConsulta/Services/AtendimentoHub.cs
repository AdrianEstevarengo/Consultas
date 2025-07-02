using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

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
                Console.WriteLine($"Atendente {userId} conectado ao grupo Atendentes");
            }
            else if (perfil == "Usuario")
            {
                // Adicionar usuário ao seu próprio grupo para receber notificações
                await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userId}");
                Console.WriteLine($"Usuário {userId} conectado ao grupo User_{userId}");
            }
        }

        public async Task JoinUserSession(string sessaoId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Sessao_{sessaoId}");
            Console.WriteLine($"Usuário conectado à sessão: {sessaoId}");
        }

        public async Task LeaveUserSession(string sessaoId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Sessao_{sessaoId}");
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User.Identity.Name;
            var perfil = Context.User.FindFirst("Perfil")?.Value;

            Console.WriteLine($"Usuário conectado: {userId}, Perfil: {perfil}, ConnectionId: {Context.ConnectionId}");

            // Automaticamente adicionar aos grupos baseado no perfil
            if (perfil == "Atendente")
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Atendentes");
                Console.WriteLine($"Atendente {userId} automaticamente adicionado ao grupo");
            }
            else if (perfil == "Usuario")
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userId}");
                Console.WriteLine($"Usuário {userId} automaticamente adicionado ao grupo User_{userId}");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = Context.User.Identity.Name;
            Console.WriteLine($"Usuário desconectado: {userId}");

            await base.OnDisconnectedAsync(exception);
        }
    }
}