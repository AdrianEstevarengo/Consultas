using AgendaConsulta.Factories;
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

            var dto = AtendimentoFactory.ListEntityParaDtoList(filaItens);
            return Json(dto);
        }


        [HttpPost]
        public async Task<IActionResult> AceitarAtendimento([FromForm] Guid filaId)
        {
            var atendenteId = User.Identity.Name;

            var filaItem = await _context.FilaAtendimento
                .Include(f => f.SessaoChat)
                .FirstOrDefaultAsync(f => f.Id == filaId);

            if (filaItem == null) return NotFound();

            filaItem.Status = StatusFila.EmAtendimento;
            filaItem.SessaoChat.Status = StatusSessao.Atendimento;
            filaItem.SessaoChat.AtendenteId = atendenteId;
            filaItem.SessaoChat.DataInicioAtendimento = DateTime.Now;

            await _context.SaveChangesAsync();

            var connectionId = HttpContext.Connection.Id;
            // ✅ Adiciona o atendente ao grupo da sessão
            await _hubContext.Groups.AddToGroupAsync(connectionId, $"Sessao_{filaItem.SessaoChat.Id}");

            // ✅ Notifica usuário e atendente (mesmo grupo)
            await _hubContext.Clients.Group($"Sessao_{filaItem.SessaoChat.Id}")
                .SendAsync("AtendimentoIniciado", new
                {
                    atendenteId,
                    mensagem = $"Seu atendimento foi aceito por {atendenteId}"
                });

            // ✅ Notifica os atendentes que a fila mudou
            await _hubContext.Clients.Group("Atendentes")
                .SendAsync("AtendimentoAceito", new
                {
                    filaId,
                    atendenteId,
                    status = "EmAtendimento"
                });

            return Ok(new { success = true, message = "Atendimento aceito com sucesso" });
        }


        //[HttpPost]
        //public async Task<IActionResult> AceitarAtendimento([FromForm] Guid filaId)
        //{
        //    var atendenteId = User.Identity.Name;

        //    var filaItem = await _context.FilaAtendimento
        //        .Include(f => f.SessaoChat)
        //        .FirstOrDefaultAsync(f => f.Id == filaId);

        //    if (filaItem == null) return NotFound();

        //    // Atualizar status
        //    filaItem.Status = StatusFila.EmAtendimento;
        //    filaItem.SessaoChat.Status = StatusSessao.Atendimento;
        //    filaItem.SessaoChat.AtendenteId = atendenteId;
        //    filaItem.SessaoChat.DataInicioAtendimento = DateTime.Now;

        //    await _context.SaveChangesAsync();

        //    // Notificar o usuário
        //    await _hubContext.Clients.User(filaItem.SessaoChat.UsuarioId)
        //        .SendAsync("AtendimentoIniciado", atendenteId);

        //    return Ok();
        //}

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
                Remetente = request.Remetente,
                DataEnvio = DateTime.Now
            };

            await _context.MenssagensChat.AddAsync(mensagem);
            await _context.SaveChangesAsync();

            var mensagemData = new
            {
                id = mensagem.Id,
                conteudo = mensagem.Conteudo,
                remetente = mensagem.Remetente,
                dataEnvio = mensagem.DataEnvio,
                sessaoChatId = mensagem.SessaoChatId
            };

            // ✅ Envia mensagem para todos do grupo da sessão
            await _hubContext.Clients.Group($"Sessao_{sessao.Id}")
                .SendAsync("MensagemRecebida", mensagemData);

            return Ok();
        }
    }
}
