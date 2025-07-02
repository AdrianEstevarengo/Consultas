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
            if (perfil == "Atendente")
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Atendentes");
            }
        }

        public async Task AceitarAtendimento(Guid filaId)
        {
            var atendenteId = Context.User.Identity.Name;
            // Lógica para aceitar atendimento
            await Clients.Group("Atendentes").SendAsync("AtendimentoAceito", filaId, atendenteId);
        }
        public async Task JoinUserSession(string sessaoId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Sessao_{sessaoId}");
        }

        public async Task LeaveUserSession(string sessaoId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Sessao_{sessaoId}");
        }
    }
}
