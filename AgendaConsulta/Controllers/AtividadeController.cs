using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Aion.Factories;
using Domain.DTOs;
using Domain.Entities;
using Infra.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AgendaConsulta.Controllers
{
    [Authorize]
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

        /*  public async Task<IActionResult> IndexAsync()
         {
             var orgao = User.FindFirst("Orgao")?.Value;
             if (orgao == null)
                 return Enumerable.Empty<Atividade>();
 
             var atividades = await _atividadeRepository.GetAtividadeByUGAsync(orgao);
             return atividades;
         } */
    }
}
