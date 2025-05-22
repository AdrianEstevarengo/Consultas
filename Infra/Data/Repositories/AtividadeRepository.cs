using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.DTOs;
using Domain.Entities;
using Domain.Enums;
using Infra.CrossCutting.Helpers;
using Infra.Data.Context;
using Infra.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infra.Data.Repositories
{
    public class AtividadeRepository : Repository<Atividade>, IAtividadeRepository
    {
        public AtividadeRepository(AgendaDbContext context)
            : base(context) { }

        public async Task<IEnumerable<AtividadeCardDto>> BuscarAtividadesPorTermo(
            string termoDeBusca,
            string ug
        )
        {
            IQueryable<Atividade> query = _context.Atividades;

            if (!string.IsNullOrEmpty(termoDeBusca))
            {
                query = query.Where(a =>
                    a.UnidadeGestora!.Sigla == ug
                    && (
                        a.NumeroProcesso.Contains(termoDeBusca)
                        || a.Objeto.Contains(termoDeBusca)
                        || a.Modalidade.Contains(termoDeBusca)
                        || a.Mesa.Contains(termoDeBusca)
                        || a.Localizacao.Contains(termoDeBusca)
                        || a.Situacao.Contains(termoDeBusca)
                        || a.NumeroCertame.Contains(termoDeBusca)
                    )
                );
            }

            var atividades = await query
                .Select(a => new AtividadeCardDto
                {
                    Id = a.Id,
                    NumeroProcesso = a.NumeroProcesso,
                    NumeroCertame = a.NumeroCertame,
                    Mesa = a.Mesa,
                    Objeto = a.Objeto,
                    IdPNCP = a.IdPNCP!,
                    Legislacao = a.Legislacao,
                    Modalidade = a.Modalidade,
                    Localizacao = a.Localizacao,
                    Situacao = a.Situacao,
                    MotivoRevogacao = a.MotivoRevogacao,
                    DataEntrada = a.DataEntrada,
                    UnidadeGestoraId = a.UnidadeGestoraId,
                    UnidadeGestora = a.UnidadeGestora,
                    Prioridade = a.Prioridade,
                    IdPrioridade = a.IdPrioridade,
                    MotivoPrioridade = a.MotivoPrioridade,
                    DataPrevisao = a.DataPrevisao,
                    EstaNaMesa = a.EstaNaMesa,
                    UltimoEvento = a.Eventos!.OrderByDescending(e => e.DataInicial)
                        .Select(e => new EventoDto
                        {
                            TipoEventoId = e.TipoEventoId,
                            TipoEventoTitulo = e.TipoEvento!.Titulo,
                            TipoEventoDescricao = e.TipoEvento.Descricao,
                            DataInicial = e.DataInicial,
                            DataFinal = e.DataFinal,
                            DataCriacao = e.DataCriacao
                        })
                        .FirstOrDefault(),
                    FusoHorarioAbertura = a.FusoHorarioAbertura,
                    DataAberturaCertame =
                        a.Eventos.Where(e => e.TipoEvento!.Titulo!.Contains("Abertura do Certame"))
                            .OrderByDescending(e => e.DataInicial)
                            .Select(e => (DateTime?)e.DataInicial)
                            .FirstOrDefault(e => e != DateTime.MinValue) ?? null
                })
                .OrderByDescending(a => a.EstaNaMesa)
                .ToListAsync();

            return atividades;
        }

        public async Task<IEnumerable<Atividade>> GetAtividadeByUGAsync(string ug)
        {
            if (mesa == "Todas")
                return await _context
                    .Atividades.OrderByDescending(a => a.DataEntrada)
                    .Include(a => a.UnidadeGestora)
                    .Include(a => a.Eventos)
                    .ThenInclude(e => e.TipoEvento)
                    .ToListAsync();
            else
                return await _context
                    .Atividades.Where(a => a.Mesa == mesa)
                    .OrderByDescending(a => a.EstaNaMesa)
                    .Include(a => a.UnidadeGestora)
                    .Include(a => a.Eventos)
                    .ThenInclude(e => e.TipoEvento)
                    .ToListAsync();
        }

        public async Task<Atividade> GetByNumeroProcessoAsync(string numeroProcesso, string ug)
        {
            var atividade = await _context
                .Atividades.AsNoTracking()
                .Include(a => a.UnidadeGestora)
                .Where(a => a.UnidadeGestora!.Sigla == ug) // ou .Nome == ug dependendo da propriedade
                .FirstOrDefaultAsync(a => a.NumeroProcesso == numeroProcesso);

            return atividade!;
        }
    }
}
