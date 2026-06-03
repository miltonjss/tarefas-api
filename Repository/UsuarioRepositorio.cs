using api_tarefas.Data;
using api_tarefas.Models;
using api_tarefas.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace api_tarefas.Repository
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly TarefasDbContext _dbContext;
        public UsuarioRepositorio(TarefasDbContext tarefasDbContext)
        {
            _dbContext = tarefasDbContext;
        }

        public async Task<Usuario> BuscarPorId(int id)
        {
            return await _dbContext.Usuarios.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Usuario>> BuscarTodosUsuarios()
        {
            return await _dbContext.Usuarios.ToListAsync();
        }
        public async Task<Usuario> AdicionarUsuario(Usuario usuario)
        {
            await _dbContext.Usuarios.AddAsync(usuario);
            await _dbContext.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario> AtualizarUsuario(Usuario usuario, int id)
        {
            var usuarioSelecionado = await BuscarPorId(id);
            if (usuarioSelecionado == null)
            {
                throw new Exception($"Usuario para o id: {id} não foi encontrado no banco de dados");
            }
            usuarioSelecionado.Name = usuario.Name;
            usuarioSelecionado.Email = usuario.Email;

            _dbContext.Usuarios.Update(usuarioSelecionado);
            await _dbContext.SaveChangesAsync();
            return usuarioSelecionado;
        }

        public async Task<bool> ApagarUsuario(int id)
        {
            var usuarioSelecionado = await BuscarPorId(id);
            if (usuarioSelecionado == null)
            {
                throw new Exception($"Usuario com id: {id} não encontrado no banco de dados");
            }

            _dbContext.Usuarios.Remove(usuarioSelecionado);
            await _dbContext.SaveChangesAsync();
            return true;
        }

    }
}
