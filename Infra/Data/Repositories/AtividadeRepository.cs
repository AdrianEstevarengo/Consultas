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

        public async Task<IEnumerable<Atividade>> BuscarAtividadesPorTermo(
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
                // NOVO: Filtro por SubObjeto
                .Where(a =>
                    string.IsNullOrEmpty(consulta.SubObjeto.ToString())
                    || a.SubObjeto == consulta.SubObjeto.ToString()
                )
                .Where(a => !consulta.DataInicial.HasValue || a.DataEntrada >= consulta.DataInicial)
                .Where(a => !consulta.DataFinal.HasValue || a.DataEntrada <= consulta.DataFinal);

            var atividades = await query.ToListAsync();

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
                .Atividades.Where(a => a.UnidadeGestora!.Sigla == ug)
                .OrderByDescending(a => a.DataEntrada)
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
