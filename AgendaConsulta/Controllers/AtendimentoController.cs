using AgendaConsulta.Factories;
using AgendaConsulta.Services;
using Domain.DTOs;
using Domain.Entities;
using Domain.Enums;
using Infra.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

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

            // Log para debug
            Console.WriteLine($"🔥 Atendimento aceito por: {atendenteId}");
            Console.WriteLine($"🎯 Usuário a ser notificado: {filaItem.SessaoChat.UsuarioId}");
            Console.WriteLine($"📋 Sessão ID: {filaItem.SessaoChat.Id}");

            // Atualizar status
            filaItem.Status = StatusFila.EmAtendimento;
            filaItem.SessaoChat.Status = StatusSessao.Atendimento;
            filaItem.SessaoChat.AtendenteId = atendenteId;
            filaItem.SessaoChat.DataInicioAtendimento = DateTime.Now;

            await _context.SaveChangesAsync();

            try
            {
                // Dados da notificação
                var notificationData = new
                {
                    atendenteId = atendenteId,
                    sessaoId = filaItem.SessaoChat.Id,
                    filaId = filaId,
                    mensagem = $"Seu atendimento foi aceito pelo atendente {atendenteId}",
                    timestamp = DateTime.Now
                };

                // 🎯 MÉTODO PRINCIPAL: Notificar pelo User ID específico
                await _hubContext.Clients.User(filaItem.SessaoChat.UsuarioId)
                       .SendAsync("AtendimentoIniciado", new
                       {
                           atendenteId = atendenteId,
                           mensagem = "Seu atendimento foi aceito!"
                       });

                // 🔄 MÉTODO ALTERNATIVO: Notificar pelo grupo do usuário
                await _hubContext.Clients.Group($"User_{filaItem.SessaoChat.UsuarioId}")
                      .SendAsync("AtendimentoIniciado", new
                      {
                          atendenteId = atendenteId,
                          mensagem = "Seu atendimento foi aceito!"
                      });

                // 📡 MÉTODO DE BACKUP: Notificar pela sessão específica
               await _hubContext.Clients.Group($"Sessao_{filaItem.SessaoChat.Id}")
                        .SendAsync("AtendimentoIniciado", new {
                            atendenteId = atendenteId,
                            mensagem = "Seu atendimento foi aceito!"
                        });


                // 🚨 MÉTODO DE TESTE: Broadcast para todos (remover em produção)
                await _hubContext.Clients.All
                    .SendAsync("AtendimentoIniciadoGlobal", new
                    {
                        UsuarioId = filaItem.SessaoChat.UsuarioId,
                        AtendenteId = atendenteId,
                        FilaId = filaId,
                        Mensagem = "Broadcast de teste - Atendimento aceito"
                    });

                // 📢 MÉTODO ADICIONAL: Notificar grupo de atendentes sobre mudança
                await _hubContext.Clients.Group("Atendentes")
                    .SendAsync("AtendimentoAceito", new
                    {
                        filaId = filaId,
                        atendenteId = atendenteId,
                        status = "EmAtendimento"
                    });

                Console.WriteLine("✅ Todas as notificações enviadas com sucesso");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao enviar notificação: {ex.Message}");
                Console.WriteLine($"🔍 Stack trace: {ex.StackTrace}");
            }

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
                Remetente = TipoRemetente.Atendente,
                DataEnvio = DateTime.Now
            };

            await _context.MenssagensChat.AddAsync(mensagem);
            await _context.SaveChangesAsync();

            // Dados da mensagem para notificação
            var mensagemData = new
            {
                id = mensagem.Id,
                conteudo = mensagem.Conteudo,
                remetente = mensagem.Remetente,
                dataEnvio = mensagem.DataEnvio,
                sessaoChatId = mensagem.SessaoChatId
            };

            try
            {
                // 🎯 Enviar para o usuário específico
                await _hubContext.Clients.User(sessao.UsuarioId)
                    .SendAsync("MensagemRecebida", mensagemData);

                // 🔄 Enviar para o grupo do usuário
                await _hubContext.Clients.Group($"User_{sessao.UsuarioId}")
                    .SendAsync("MensagemRecebida", mensagemData);

                // 📡 Enviar para a sessão específica
                await _hubContext.Clients.Group($"Sessao_{sessao.Id}")
                    .SendAsync("MensagemRecebida", mensagemData);

                Console.WriteLine($"✅ Mensagem enviada para usuário: {sessao.UsuarioId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao enviar mensagem via SignalR: {ex.Message}");
            }

            return Ok();
        }
    }
}
