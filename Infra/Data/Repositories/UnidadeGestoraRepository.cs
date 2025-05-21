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
    public class UnidadeGestoraRepository : Repository<UnidadeGestora>, IUnidadeGestoraRepository
    {
        public UnidadeGestoraRepository(AgendaDbContext context)
            : base(context) { }

        public async Task<IEnumerable<UnidadeGestora>> GetAllUnidadeGestorasAsync()
        {
            return await _context.UnidadesGestoras.OrderBy(u => u.Sigla).ToListAsync();
        }

        public async Task<UnidadeGestora?> GetBySiglaAsync(string sigla)
        {
            return await _context
                .UnidadesGestoras.Where(u =>
                    u.Sigla!.Equals(sigla, StringComparison.CurrentCultureIgnoreCase)
                )
                .FirstAsync();
        }
    }
}
