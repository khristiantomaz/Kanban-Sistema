using KanbanSite.Models;

namespace KanbanSite.DTO
{
    public class CadastroAtividadeDTO
    {
        public int Id { get; set; }
      
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public int StatusId { get; set; }
        

    }
}
