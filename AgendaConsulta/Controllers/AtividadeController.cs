using AgendaConsulta.Factories;
using AgendaConsulta.Models;
using Domain.DTOs;
using Domain.Entities;
using Domain.Enums;
using Infra.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

[Authorize]
public class AtividadeController : Controller
{
    private readonly IAtividadeRepository _atividadeRepository;
    private readonly IUnidadeGestoraRepository _unidadeGestoraRepository;
    private readonly IAgendaRepository _agendaRepository;

    public AtividadeController(
        IAtividadeRepository atividadeRepository,
        IUnidadeGestoraRepository unidadeGestoraRepository,
        IAgendaRepository agendaRepository
    )
    {
        _atividadeRepository = atividadeRepository;
        _unidadeGestoraRepository = unidadeGestoraRepository;
        _agendaRepository = agendaRepository;
    }

    public async Task<ActionResult> CreateAsync()
    {

        var unidadesGestoras = await _unidadeGestoraRepository.GetAllUnidadeGestorasAsync();
        ViewBag.UnidadesGestoras = new SelectList(unidadesGestoras, "Id", "Sigla");
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> CreateAsync(ProcessoAgenda viewModel)
    {
        var unidadesGestoras = await _unidadeGestoraRepository.GetAllUnidadeGestorasAsync();

        if (ModelState.IsValid)
        {
            // Obter o valor do órgão do usuário logado
            var orgao = User.FindFirst("Orgao")?.Value;

            if (string.IsNullOrEmpty(viewModel.Situacao))
            {
                viewModel.Situacao = SituacaoAtividadeEnum.Andamento.ToString();
            }

            // Verificar se o NumeroProcesso já existe
            var existeAtividade = await _atividadeRepository.GetByNumeroProcessoAsync(viewModel.NumeroProcesso!, orgao!);

            if (existeAtividade != null)
            {
                ModelState.AddModelError(
                    "NumeroProcesso",
                    "Número do Processo já existe. tente como um complementar ex.:\"C1\"."
                );
                ViewBag.UnidadesGestoras = new SelectList(unidadesGestoras, "Id", "Sigla");
                return View(viewModel);
            }

            await _agendaRepository.InsertAsync(viewModel);
            await _agendaRepository.SaveAsync();

            ViewBag.UnidadesGestoras = new SelectList(unidadesGestoras, "Id", "Sigla");
            return RedirectToAction("Create", "Atividade");
        }
        return View(viewModel);
    }

    [HttpPost]
    public async Task<List<ProcessoAgenda>> BuscarProcessos(ConsultaDto consulta)
    {
        try
        {
            if (!consulta.ValidarDatas())
            {
                return new List<ProcessoAgenda>();
            }

            var orgao = User.FindFirst("Orgao")?.Value;
            var atividades = await _agendaRepository.BuscarProcessosPorTermo(consulta, orgao!);

            return atividades.ToList();
        }
        catch
        {
            throw;
        }
    }

    public async Task<IActionResult> IndexAsync()
    {
        var orgao = User.FindFirst("Orgao")?.Value;
        var atividades = await _agendaRepository.GetProcessoByUGAsync("SUPEL");

        var atividadeViewModel = AtividadeFactory.ListEntityParaListProcessoAgendaViewModel(atividades);
        var unidadesGestoras = await _unidadeGestoraRepository.GetAllUnidadeGestorasAsync();

        var settings = new JsonSerializerSettings
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        };

        ViewBag.UnidadesGestoras = new SelectList(unidadesGestoras, "Id", "Sigla");
        ViewBag.AtividadesJson = JsonConvert.SerializeObject(atividades, settings);

        return View(atividadeViewModel);
    }

    [HttpPost]
    public async Task<IActionResult> CarregarConteudoDinamico(string atividadesJson)
    {
        try
        {
            var atividades = JsonConvert.DeserializeObject<List<ProcessoAgenda>>(atividadesJson ?? "[]");
            var atividadeViewModel = AtividadeFactory.ListEntityParaListProcessoAgendaViewModel(atividades);

            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            ViewBag.AtividadesJson = JsonConvert.SerializeObject(atividades, settings);
            return PartialView("_ConteudoDinamico", atividadeViewModel);
        }
        catch
        {
            return PartialView("_ConteudoDinamico", new List<ProcessoAgendaViewModel>());
        }
    }
}