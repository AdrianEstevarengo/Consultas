using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Infra.Data.Repositories.Interfaces
{
    public interface IUnidadeGestoraRepository : IRepository<UnidadeGestora>
    {
        Task<UnidadeGestora?> GetBySiglaAsync(string sigla);
        Task<IEnumerable<UnidadeGestora>> GetAllUnidadeGestorasAsync();
    }
}
