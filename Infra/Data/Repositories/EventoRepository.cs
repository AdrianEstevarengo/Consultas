using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Infra.Data.Context;
using Infra.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infra.Data.Repositories
{
    public class EventoRepository : Repository<Evento>, IEventoRepository
    {
        public EventoRepository(AgendaDbContext context)
            : base(context) { }

        public async Task<IEnumerable<Evento>> ConsultarEventosPorAtividadeId(Guid atividadeId)
        {
            var eventos = await _context
                .Eventos.AsNoTracking()
                .Where(e => e.AtividadeId == atividadeId)
                .ToListAsync();

            return eventos;
        }
    }
}
