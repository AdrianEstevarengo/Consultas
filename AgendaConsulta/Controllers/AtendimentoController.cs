using Infra.Data.Context;
using Microsoft.AspNetCore.Mvc;

namespace AgendaConsulta.Controllers
{
    public class AtendimentoController : Controller
    {
        private readonly AgendaDbContext _context;

        public AtendimentoController(AgendaDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var atendentes = _context.Atendentes.ToList();
            return View(atendentes);
        }
    }
}
