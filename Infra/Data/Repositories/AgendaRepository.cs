using Domain.DTOs;
using Domain.Entities;
using Infra.Data.Context;
using Infra.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infra.Data.Repositories
{
    public class AgendaRepository : Repository<ProcessoAgenda>, IAgendaRepository
    {
        private readonly AgendaDbContext _agendaContext;

        public AgendaRepository(AgendaDbContext context) : base(context)
        {
            _agendaContext = context;
        }

        public async Task<ProcessoAgenda> GetByNumeroProcessoAsync(string numeroProcesso, string ug)
        {
            var atividade = await _agendaContext
                .ProcessosAgenda.AsNoTracking()
                .Include(a => a.UnidadeGestoraId)
                .Where(a => a.UnidadeGestoraId!.ToString() == ug) // ou .Nome == ug dependendo da propriedade
                .FirstOrDefaultAsync(a => a.NumeroProcesso == numeroProcesso);

            return atividade!;
        }
        public async Task<IEnumerable<ProcessoAgenda>> GetAtividadeByUGAsync(string ug)
        {
            IQueryable<ProcessoAgenda> query = _agendaContext.ProcessosAgenda.AsNoTracking();

            if (ug != "SUPEL")
            {
                query = query.Where(a => a.UnidadeGestoraId.ToString() == ug);
            }

            query = query
                .OrderByDescending(a => a.DataPrevisao);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<ProcessoAgenda>> BuscarProcessosPorTermo(ConsultaDto consulta, string ug)
        {
            IQueryable<ProcessoAgenda> query = _agendaContext.ProcessosAgenda.AsNoTracking();

            if (ug != "SUPEL")
            {
                query = query.Where(a => a.UnidadeGestoraId.ToString() == ug);
            }

            if (consulta.UnidadeGestoraId.HasValue)
            {
                query = query.Where(p => p.UnidadeGestoraId == consulta.UnidadeGestoraId.Value);
            }

            query = query
                .Where(p => string.IsNullOrEmpty(consulta.PalavraChave) || p.Objeto.Contains(consulta.PalavraChave))
                .Where(p => string.IsNullOrEmpty(consulta.NumeroProcesso) || p.NumeroProcesso.Contains(consulta.NumeroProcesso))
                .Where(p => consulta.SubObjeto == null || p.Temas == consulta.SubObjeto)
                .Where(p => !consulta.DataInicial.HasValue || p.DataPrevisao >= consulta.DataInicial)
                .Where(p => !consulta.DataFinal.HasValue || p.DataPrevisao <= consulta.DataFinal);

            var processos = await query.ToListAsync();

            var situacoesPermitidas = new List<string>();

            if (consulta.EmAndamento)
            {
                situacoesPermitidas.Add("Andamento");
            }

            if (consulta.Concluidos)
            {
                situacoesPermitidas.Add("Exito");
                situacoesPermitidas.Add("Finalizado_parcial");
            }

            if (consulta.Deserto)
            {
                situacoesPermitidas.Add("Deserto");
            }

            if (consulta.Revogado)
            {
                situacoesPermitidas.Add("Revogado");
            }

            if (consulta.Atrasados)
            {
                processos = processos
                    .Where(p => p.DataPrevisao < DateTime.Now && p.Situacao != "Exito")
                    .ToList();
            }

            if (situacoesPermitidas.Any())
            {
                processos = processos.Where(p => situacoesPermitidas.Contains(p.Situacao)).ToList();
            }

            return processos;
        }
    }
}
