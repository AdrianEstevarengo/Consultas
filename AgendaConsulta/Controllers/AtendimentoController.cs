using AgendaConsulta.Services;
using Domain.Enums;
using Infra.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AgendaConsulta.Controllers
{
    public class AtendimentoController : Controller
    {
        private readonly AgendaDbContext _context;
        private readonly IHubContext<AtendimentoHub> _hubContext;

        public AtendimentoController(AgendaDbContext context, IHubContext<AtendimentoHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> Index()
        {
            var filaItens = await _context.FilaAtendimento
               //.Where(f => f.Status == StatusFila.Aguardando) // Removido filtro de status
               .OrderBy(f => f.DataSolicitacao)
               .Include(f => f.SessaoChat)
               .ThenInclude(s => s.Mensagens)
               .ToListAsync();

            return View(filaItens);
        }

        [HttpGet]
        public async Task<IActionResult> ObterFilaAtendimento()
        {
            var filaItens = await _context.FilaAtendimento
                .Where(f => f.Status == StatusFila.Aguardando)
                .OrderBy(f => f.DataSolicitacao)
                .Include(f => f.SessaoChat)
                .ThenInclude(s => s.Mensagens)
                .ToListAsync();

            return Json(filaItens);
        }

        [HttpPost]
        public async Task<IActionResult> AceitarAtendimento(Guid filaId)
        {
            var atendenteId = User.Identity.Name;

            var filaItem = await _context.FilaAtendimento
                .Include(f => f.SessaoChat)
                .FirstOrDefaultAsync(f => f.Id == filaId);

            if (filaItem == null) return NotFound();

            // Atualizar status
            filaItem.Status = StatusFila.EmAtendimento;
            filaItem.SessaoChat.Status = StatusSessao.Atendimento;
            filaItem.SessaoChat.AtendenteId = atendenteId;
            filaItem.SessaoChat.DataInicioAtendimento = DateTime.Now;

            await _context.SaveChangesAsync();

            // Notificar o usuário
            await _hubContext.Clients.User(filaItem.SessaoChat.UsuarioId)
                .SendAsync("AtendimentoIniciado", atendenteId);

            return Ok();
        }
    }
}
