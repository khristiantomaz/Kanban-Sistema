using KanbanSite.DTO;
using KanbanSite.Models;

namespace KanbanSite.Service.Atividade
{
    public interface IAtividadeInterface 
    {
        Task<List<AtividadeModel>> BuscarAtividade();
        Task<List<StatusModel>> BuscarStatus();
        Task<AtividadeModel> CadastrarAtividade(CadastroAtividadeDTO cadastroAtividadeDTO);

    }
}
