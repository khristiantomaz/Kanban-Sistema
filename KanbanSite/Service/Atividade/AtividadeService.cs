using KanbanSite.DTO;
using KanbanSite.Models;
using KanbanSite.Data;
using Microsoft.EntityFrameworkCore;

namespace KanbanSite.Service.Atividade
{
    public class AtividadeService : IAtividadeInterface
    {
        private readonly AppDbContext _context;

        public AtividadeService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<List<AtividadeModel>> BuscarAtividade()
        {
            try
            {
                var atividades = await _context.Atividades.Include(x => x.Status).ToListAsync();

                return atividades;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<StatusModel>> BuscarStatus()
        {
            try {

                var status = await _context.Status.ToListAsync();
                return status;
              
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<AtividadeModel> CadastrarAtividade(CadastroAtividadeDTO cadastroAtividadeDTO)
        {
            try { 

                Random random = new Random();

                var atividade = new AtividadeModel
                {
                    
                    
                    Matricula = random.Next(1000, 99999), 
                    Titulo = cadastroAtividadeDTO.Titulo,
                    Descricao = cadastroAtividadeDTO.Descricao,
                    StatusId = cadastroAtividadeDTO.StatusId
                };
                _context.Atividades.Add(atividade);
                await _context.SaveChangesAsync();
                return atividade;
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
