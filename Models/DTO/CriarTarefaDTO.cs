using api_tarefas.Enums;

namespace api_tarefas.Models.DTO
{
    public class CriarTarefaDTO
    {
        public string Name { get; set; }
        public string Descricao { get; set; }
        public StatusTarefa Status { get; set; }
        public int? UsuarioId { get; set; }
    }
}
