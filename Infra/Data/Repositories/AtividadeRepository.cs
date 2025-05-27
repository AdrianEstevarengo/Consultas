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
            IQueryable<Atividade> query = _context
                .Atividades.AsNoTracking();

            // Filtro por Unidade Gestora (UG)
            if (ug != "SUPEL")
            {
                query = query.Where(a => a.UnidadeGestora!.Sigla == ug);
            }

            // Filtro adicional por UnidadeGestoraId, se informado no DTO
            if (consulta.UnidadeGestoraId.HasValue)
            {
                query = query.Where(a => a.UnidadeGestoraId == consulta.UnidadeGestoraId.Value);
            }

            query = query
                .Where(a =>
                    string.IsNullOrEmpty(consulta.PalavraChave)
                    || a.Objeto.Contains(consulta.PalavraChave)
                )
                .Where(a =>
                    string.IsNullOrEmpty(consulta.NumeroProcesso)
                    || a.NumeroProcesso.Contains(consulta.NumeroProcesso)
                )
                // Filtro por SubObjeto
                .Where(a =>
                    consulta.SubObjeto == null
                    || a.SubObjeto == consulta.SubObjeto.ToString()
                )
                // Filtro por EOrgao
                .Where(a =>
                    consulta.EOrgao == null
                    || a.SubObjeto == consulta.EOrgao.ToString()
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
            if (consulta.Deserto)
            {
                situacoesPermitidas.Add(SituacaoAtividadeEnum.Deserto.ToString());
            }
            if (consulta.Revogado)
            {
                situacoesPermitidas.Add(SituacaoAtividadeEnum.Revogado.ToString());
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
            IQueryable<Atividade> query = _context.Atividades.AsNoTracking();

            if (ug != "SUPEL")
            {
                query = query.Where(a => a.UnidadeGestora!.Sigla == ug);
            }

            // Aplicar ordenação e includes antes de executar
            query = query
                .OrderByDescending(a => a.DataEntrada)
                .Include(a => a.UnidadeGestora)
                .Include(a => a.Eventos)
                .ThenInclude(e => e.TipoEvento);

            // Executar a query e retornar o resultado
            return await query.ToListAsync();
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
