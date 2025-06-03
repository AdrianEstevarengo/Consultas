using AgendaConsulta.Factories;
using AgendaConsulta.Models;
using Infra.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Diagnostics;

namespace AgendaConsulta.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IAtividadeRepository _atividadeRepository;
    private readonly IUnidadeGestoraRepository _unidadeGestoraRepository;
    private readonly IAgendaRepository _agendaRepository;

    public HomeController(
        ILogger<HomeController> logger,
        IAtividadeRepository atividadeRepository,
        IUnidadeGestoraRepository unidadeGestoraRepository,
        IAgendaRepository agendaRepository
    )
    {
        _logger = logger;
        _atividadeRepository = atividadeRepository;
        _unidadeGestoraRepository = unidadeGestoraRepository;
        _agendaRepository = agendaRepository;
    }

    public async Task<IActionResult> IndexAsync()
     {
        var orgao = User.FindFirst("Orgao")?.Value;

        var atividades = await _atividadeRepository.GetAtividadeByUGAsync(orgao);
        var atividadesViewModel = AtividadeFactory.ListEntityParaListAtividadeViewModel(atividades);

        var procesos = await _agendaRepository.GetProcessoByUGAsync(orgao);
        var procesosViewModel = AtividadeFactory.ListEntityParaListProcessoAgendaViewModel(procesos);


        var unidadesGestoras = await _unidadeGestoraRepository.GetAllUnidadeGestorasAsync();

        var settings = new JsonSerializerSettings
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        };

        var viewModel = new HomeViewModel
        {
            Processos = procesosViewModel,
            Atividades = atividadesViewModel
        };

        ViewBag.UnidadesGestoras = new SelectList(unidadesGestoras, "Id", "Sigla");
        ViewBag.AtividadesJson = JsonConvert.SerializeObject(atividades, settings);

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
