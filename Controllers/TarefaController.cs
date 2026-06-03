using api_tarefas.Models;
using api_tarefas.Models.DTO;
using api_tarefas.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace api_tarefas.Controllers
{
    [Route("api/v1/tarefa")]
    [ApiController]
    public class TarefaController : ControllerBase
    {
        private readonly ITarefaRepositorio _tarefaRepositorio;

        public TarefaController(ITarefaRepositorio tarefaRepositorio)
        {
            _tarefaRepositorio = tarefaRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<Tarefa>>> BuscarTarefas()
        {
            var tarefas = await _tarefaRepositorio.BuscarTarefas();
            return Ok(tarefas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tarefa>> BuscarTarefasId(int id)
        {
            var tarefa = await _tarefaRepositorio.BuscarTarefaId(id);
            return Ok(tarefa);
        }
        [HttpPost]
        public async Task<ActionResult<Tarefa>> AdicionarTarefa([FromBody]CriarTarefaDTO dto)
        {
            var tarefa = new Tarefa
            {
                Name = dto.Name,
                Descricao = dto.Descricao,
                Status = dto.Status,
                UsuarioId = dto.UsuarioId
            };
            var adicionado = await _tarefaRepositorio.AdicionarTarefa(tarefa);
            return Ok(adicionado);
        }

        [HttpPut]
        public async Task<ActionResult<Tarefa>> AtualizarTarefa([FromBody]Tarefa tarefa, int id)
        {
            var atualizado = await _tarefaRepositorio.AtualizarTarefa(tarefa, id);
            return Ok(atualizado);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Tarefa>> RemoverTarefa(int id)
        {
            var deletado = await _tarefaRepositorio.RemoverTarefa(id);
            return Ok(deletado);
        }
    }
}
