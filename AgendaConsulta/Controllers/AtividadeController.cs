using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Domain.DTOs;
using Domain.Entities;
using Infra.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AgendaConsulta.Controllers
{
    public class AtividadeController : Controller
    {
        private readonly IAtividadeRepository _atividadeRepository;
        private readonly IUnidadeGestoraRepository _unidadeGestoraRepository;

        public AtividadeController(
            IAtividadeRepository atividadeRepository,
            IUnidadeGestoraRepository unidadeGestoraRepository
        )
        {
            _atividadeRepository = atividadeRepository;
            _unidadeGestoraRepository = unidadeGestoraRepository;
        }

        public async Task<IEnumerable<Atividade>> Index()
        {
            var atividades = await _atividadeRepository.GetAtividadeByMesaAsync("Todas");
            return atividades;
        }
    }
}
