using Aion.Factories;
using Aion.ViewModels;
using Domain.DTOs;
using Domain.Entities;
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

    public AtividadeController(
        IAtividadeRepository atividadeRepository,
        IUnidadeGestoraRepository unidadeGestoraRepository
    )
    {
        _atividadeRepository = atividadeRepository;
        _unidadeGestoraRepository = unidadeGestoraRepository;
    }

    [HttpPost]
    public async Task<List<Atividade>> BuscarProcessos(ConsultaDto consulta)
    {
        try
        {
            if (!consulta.ValidarDatas())
            {
                return new List<Atividade>();
            }

            var orgao = User.FindFirst("Orgao")?.Value;
            var atividades = await _atividadeRepository.BuscarAtividadesPorTermo(consulta, orgao!);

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
        var atividades = await _atividadeRepository.GetAtividadeByUGAsync("SUPEL");
        var atividadeViewModel = AtividadeFactory.ListEntityParaListAtividadeViewModel(atividades);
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
            var atividades = JsonConvert.DeserializeObject<List<Atividade>>(atividadesJson ?? "[]");
            var atividadeViewModel = AtividadeFactory.ListEntityParaListAtividadeViewModel(atividades);

            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            ViewBag.AtividadesJson = JsonConvert.SerializeObject(atividades, settings);

            return PartialView("_ConteudoDinamico", atividadeViewModel);
        }
        catch
        {
            return PartialView("_ConteudoDinamico", new List<AtividadeViewModel>());
        }
    }
}