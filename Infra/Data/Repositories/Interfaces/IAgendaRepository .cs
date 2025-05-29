using Domain.Entities;

namespace Infra.Data.Repositories.Interfaces
{
    public interface IAgendaRepository : IRepository<ProcessoAgenda>
    {
        Task<IEnumerable<ProcessoAgenda>> GetAtividadeByUGAsync(string ug);
    }
}
