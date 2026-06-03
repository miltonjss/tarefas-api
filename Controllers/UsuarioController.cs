using api_tarefas.Models;
using api_tarefas.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api_tarefas.Controllers
{
    [Route("api/v1/usuario")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioController(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<Usuario>>> BuscarTodosUsuarios()
        {
            var usuarios = await _usuarioRepositorio.BuscarTodosUsuarios();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> BuscarPorId(int id)
        {
            var usuario = await _usuarioRepositorio.BuscarPorId(id);
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<ActionResult<Usuario>> AdicionarUsuario([FromBody]Usuario usuario)
        {
            var adicionado = await _usuarioRepositorio.AdicionarUsuario(usuario);
            return Ok(adicionado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Usuario>> AtualizarUsuario([FromBody]Usuario usuario, int id)
        {
            var atualizado = await _usuarioRepositorio.AtualizarUsuario(usuario,id);
            return Ok(atualizado);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<Usuario>> DeletarUsuario(int id)
        {
            var deletado = await _usuarioRepositorio.ApagarUsuario(id);
            return Ok(deletado);
        }
    }
}
