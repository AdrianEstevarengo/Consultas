using AgendaConsulta.Services;
using Domain.DTOs;
using Domain.Entities;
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
                .OrderBy(f => f.DataSolicitacao)
                .Include(f => f.SessaoChat)
                .ThenInclude(s => s.Mensagens)
                .ToListAsync();

            return View(filaItens);
        }

        [HttpPost]
        public async Task<IActionResult> AceitarAtendimento([FromForm] Guid filaId)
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

        [HttpGet]
        public async Task<IActionResult> ObterMensagens(Guid sessaoId)
        {
            var mensagens = await _context.MenssagensChat
                .Where(m => m.SessaoChatId == sessaoId)
                .OrderBy(m => m.DataEnvio)
                .Select(m => new {
                    id = m.Id,
                    conteudo = m.Conteudo,
                    remetente = m.Remetente,
                    dataEnvio = m.DataEnvio,
                    sessaoChatId = m.SessaoChatId
                })
                .ToListAsync();

            return Json(mensagens);
        }

        [HttpPost]
        public async Task<IActionResult> EnviarMensagem([FromBody] EnviarMensagemRequest request)
        {
            var sessao = await _context.SessoesChat
                .FirstOrDefaultAsync(s => s.Id == request.SessaoId);

            if (sessao == null) return NotFound();

            var mensagem = new MensagemChat
            {
                Id = Guid.NewGuid(),
                SessaoChatId = request.SessaoId,
                Conteudo = request.Conteudo,
                Remetente = TipoRemetente.Atendente,
                DataEnvio = DateTime.Now
            };

            await _context.MenssagensChat.AddAsync(mensagem);
            await _context.SaveChangesAsync();

            // Enviar via SignalR para o usuário
            await _hubContext.Clients.User(sessao.UsuarioId)
                .SendAsync("MensagemRecebida", new
                {
                    id = mensagem.Id,
                    conteudo = mensagem.Conteudo,
                    remetente = mensagem.Remetente,
                    dataEnvio = mensagem.DataEnvio,
                    sessaoChatId = mensagem.SessaoChatId
                });

            return Ok();
        }
    }
}
