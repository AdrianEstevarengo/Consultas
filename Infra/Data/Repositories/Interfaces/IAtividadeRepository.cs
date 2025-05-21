using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.DTOs;
using Domain.Entities;
using Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Infra.Data.Repositories.Interfaces
{
    public interface IAtividadeRepository : IRepository<Atividade>
    {
        Task<IEnumerable<AtividadeCardDto>> BuscarAtividadesPorTermo(
            string termoDeBusca,
            string mesa
        );
        Task<IEnumerable<Atividade>> GetAtividadeByMesaAsync(string mesa);

        Task<Atividade> GetByNumeroProcessoAsync(string numeroProcesso);
    }
}
