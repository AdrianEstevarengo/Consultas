using System.Diagnostics;
using AgendaConsulta.Models;
using Aion.Factories;
using Infra.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AgendaConsulta.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IAtividadeRepository _atividadeRepository;
    private readonly IUnidadeGestoraRepository _unidadeGestoraRepository;

    public HomeController(
        ILogger<HomeController> logger,
        IAtividadeRepository atividadeRepository,
        IUnidadeGestoraRepository unidadeGestoraRepository
    )
    {
        _logger = logger;
        _atividadeRepository = atividadeRepository;
        _unidadeGestoraRepository = unidadeGestoraRepository;
    }

    public async Task<IActionResult> IndexAsync()
    {
        var orgao = User.FindFirst("Orgao")?.Value;
        var atividades = await _atividadeRepository.GetAtividadeByUGAsync("SUPEL");
        var atividadeViewModel = AtividadeFactory.ListEntityParaListAtividadeViewModel(atividades);

        var settings = new JsonSerializerSettings
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        };

        ViewBag.AtividadesJson = JsonConvert.SerializeObject(atividades, settings);

        return View(atividadeViewModel);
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
