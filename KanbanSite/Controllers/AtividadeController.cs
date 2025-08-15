using KanbanSite.Service.Atividade;
using Microsoft.AspNetCore.Mvc;

namespace KanbanSite.Controllers
{
    public class AtividadeController : Controller
    {
        private readonly IAtividadeInterface _atividadeInterface;   

        public AtividadeController( IAtividadeInterface atividadeInterface)
        {
            _atividadeInterface = atividadeInterface;

        }
        public async Task<IActionResult> Index()

        {
            var atividades =  await _atividadeInterface.BuscarAtividade();
            return View(atividades);
        }
    }
}
