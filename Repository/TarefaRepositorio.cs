using api_tarefas.Data;
using api_tarefas.Models;
using api_tarefas.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace api_tarefas.Repository
{
    public class TarefaRepositorio : ITarefaRepositorio
    {
        private readonly TarefasDbContext _dbContext;

        public TarefaRepositorio(TarefasDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Tarefa>> BuscarTarefas()
        {
            return await _dbContext.Tarefas.Include(x => x.Usuario).ToListAsync();
        }
        public async Task<Tarefa> BuscarTarefaId(int id)
        {
            return await _dbContext.Tarefas.Include(x => x.Usuario).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Tarefa> AdicionarTarefa(Tarefa tarefa)
        {
            if (tarefa.UsuarioId.HasValue && tarefa.UsuarioId > 0)
            {
                var usuarioExiste = await _dbContext.Usuarios
                    .AnyAsync(u => u.Id == tarefa.UsuarioId);
                if (!usuarioExiste)
                {
                    tarefa.UsuarioId = null;
                }
            }
            else
            {
                tarefa.UsuarioId = null;
            }
            await _dbContext.Tarefas.AddAsync(tarefa);
            await _dbContext.SaveChangesAsync();
            return tarefa;
        }

        public async Task<Tarefa> AtualizarTarefa(Tarefa tarefa, int id)
        {
            var encontrado = await BuscarTarefaId(id);
            if (encontrado == null)
            {
                throw new Exception($"Tarefa com id {id} não encontrado");
            }
            encontrado.Name = tarefa.Name;
            encontrado.Descricao = tarefa.Descricao;
            encontrado.Status = tarefa.Status;
            encontrado.UsuarioId = tarefa.UsuarioId;

            _dbContext.Tarefas.Update(encontrado);
            await _dbContext.SaveChangesAsync();
            return encontrado;
        }

        public async Task<bool> RemoverTarefa(int id)
        {
            var encontrado = await BuscarTarefaId(id);
            if (encontrado == null)
            {
                throw new Exception($"Tarefa com id {id} não foi encontrada");
            }
            _dbContext.Tarefas.Remove(encontrado);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
