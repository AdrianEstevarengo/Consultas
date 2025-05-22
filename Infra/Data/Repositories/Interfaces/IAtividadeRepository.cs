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
            ConsultaDto consulta,
            string ug
        );
        Task<IEnumerable<Atividade>> GetAtividadeByUGAsync(string ug);

        Task<Atividade> GetByNumeroProcessoAsync(string numeroProcesso, string ug);
    }
}
