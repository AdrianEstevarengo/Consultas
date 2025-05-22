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
            ConsultaDto consulta,
            string ug
        )
        {
            var query = _context
                .Atividades.Where(a => a.UnidadeGestora!.Sigla == ug)
                .Where(a =>
                    string.IsNullOrEmpty(consulta.PalavraChave)
                    || a.Objeto.Contains(consulta.PalavraChave)
                )
                .Where(a =>
                    string.IsNullOrEmpty(consulta.NumeroProcesso)
                    || a.NumeroProcesso.Contains(consulta.NumeroProcesso)
                )
                .Where(a => !consulta.DataInicial.HasValue || a.DataEntrada >= consulta.DataInicial)
                .Where(a => !consulta.DataFinal.HasValue || a.DataEntrada <= consulta.DataFinal);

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
                .ToListAsync();

            var situacoesPermitidas = new List<string>();

            if (consulta.EmAndamento)
            {
                situacoesPermitidas.Add(SituacaoAtividadeEnum.Andamento.ToString());
            }

            if (consulta.Concluidos)
            {
                situacoesPermitidas.Add(SituacaoAtividadeEnum.Exito.ToString());
                situacoesPermitidas.Add(SituacaoAtividadeEnum.Finalizado_parcial.ToString());
            }

            if (consulta.Atrasados)
            {
                atividades = atividades
                    .Where(a =>
                        a.DataPrevisao < DateTime.Now
                        && (a.Situacao != SituacaoAtividadeEnum.Exito.ToString())
                    )
                    .ToList();
            }
            if (situacoesPermitidas.Any())
            {
                atividades = atividades
                    .Where(a => situacoesPermitidas.Contains(a.Situacao))
                    .ToList();
            }

            return atividades;
        }

        public async Task<IEnumerable<Atividade>> GetAtividadeByUGAsync(string ug)
        {
            return await _context
                .Atividades.Include(a => a.UnidadeGestora)
                .Where(a => a.UnidadeGestora!.Sigla == ug) // ou .Nome == ug dependendo da propriedade
                .OrderByDescending(a => a.DataEntrada)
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
