using api_tarefas.Models;

namespace api_tarefas.Repository.Interfaces
{
    public interface ITarefaRepositorio
    {
        Task<List<Tarefa>> BuscarTarefas();
        Task<Tarefa> BuscarTarefaId(int id);
        Task<Tarefa> AdicionarTarefa(Tarefa tarefa);
        Task<Tarefa> AtualizarTarefa(Tarefa tarefa, int id);
        Task<bool> RemoverTarefa(int id);
    }
}
