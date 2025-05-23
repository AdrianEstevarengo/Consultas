using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AgendaConsulta.Models;
using Aion.Factories;
using Aion.ViewModels;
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

        [HttpPost]
        public async Task<List<AtividadeViewModel>> BuscarProcessos(ConsultaDto consulta)
        {
            try
            {
                if (!consulta.ValidarDatas())
                {
                    return new List<AtividadeViewModel>();
                }
                var orgao = User.FindFirst("Orgao")?.Value;
                var atividades = await _atividadeRepository.BuscarAtividadesPorTermo(
                    consulta,
                    orgao!
                );
                var atividadeViewModel = AtividadeFactory.ListEntityParaListAtividadeViewModel(
                    atividades
                );
                return atividadeViewModel;
            }
            catch
            {
                throw;
            }
        }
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
