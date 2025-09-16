using Microsoft.AspNetCore.Mvc;
using Api_Tarefas.Models;

namespace Api_Tarefas.Controllers
{
    [Route("/Tarefas")]
    [ApiController]
    public class TarefasController : ControllerBase
    {
        private static List<Tarefa> _listaTarefas = new List<Tarefa>()
        {
            new Tarefa(){ Id = 1, Descricao = "Fazer o Projeto de PADB", DataAbertura = DateTime.Now, Status = "Aberta" },
            new Tarefa(){ Id = 2, Descricao = "Projeto tcc", DataAbertura = DateTime.Now, Status = "Aberta" },
            new Tarefa(){ Id = 3, Descricao = "Estudar para a prova de POO", DataAbertura = DateTime.Now, Status = "Aberta" }
        };
        private static int _proximoId = 4;
        [HttpGet("Tarefas Cadastradas")]
        public IActionResult BuscarTodasTarefas()
        {
            return Ok(_listaTarefas);
        }
        [HttpGet("Buscar Tarefas Pelo {id}")]
        public IActionResult BuscarTarefaPorId(int id)
        {
            var tarefa = _listaTarefas.FirstOrDefault(t => t.Id == id);
            if (tarefa == null)
            {
                return NotFound(new { mensagem = "Tarefa não encontrada" });
            }
            return Ok(tarefa);
        }
        [HttpPost("Cadastrar Nova Tarefa")]
        public IActionResult CadastrarTarefa([FromBody] Tarefa novaTarefa)
        {
            if (novaTarefa == null || string.IsNullOrWhiteSpace(novaTarefa.Descricao))
            {
                return BadRequest(new { mensagem = "Descrição da tarefa é obrigatória" });
            }
            novaTarefa.Id = _proximoId++;
            novaTarefa.DataAbertura = DateTime.Now;
            novaTarefa.Status = "Aberta";
            _listaTarefas.Add(novaTarefa);
            return CreatedAtAction(nameof(BuscarTarefaPorId), new { id = novaTarefa.Id }, novaTarefa);
        }
        [HttpPut("Atualizar tarefa Pelo{id}")]
        public IActionResult AtualizarTarefa(int id, [FromBody] Tarefa tarefaAtualizada)
        {
            var tarefaExistente = _listaTarefas.FirstOrDefault(t => t.Id == id);
            if (tarefaExistente == null)
            {
                return NotFound(new { mensagem = "Tarefa não encontrada" });
            }
            if (tarefaAtualizada == null || string.IsNullOrWhiteSpace(tarefaAtualizada.Descricao))
            {
                return BadRequest(new { mensagem = "Descrição da tarefa é obrigatória" });
            }
            tarefaExistente.Descricao = tarefaAtualizada.Descricao;
            tarefaExistente.Status = tarefaAtualizada.Status;
            if (tarefaAtualizada.Status.ToLower() == "fechada" && tarefaExistente.DataFechamento == default)
            {
                tarefaExistente.DataFechamento = DateTime.Now;
            }
            return NoContent();
        }
        [HttpPut("Fechar Tarefa Pelo{id}")]
        public IActionResult FecharTarefa(int id)
        {
            var tarefaExistente = _listaTarefas.FirstOrDefault(t => t.Id == id);
            if (tarefaExistente == null)
            {
                return NotFound(new { mensagem = "Tarefa não encontrada" });
            }
            tarefaExistente.Status = "Fechada";
            tarefaExistente.DataFechamento = DateTime.Now;
            return NoContent();
        }
        [HttpDelete("Deletar Tarefa pelo {id}")]
        public IActionResult DeletarTarefa(int id)
        {
            var tarefaExistente = _listaTarefas.FirstOrDefault(t => t.Id == id);
            if (tarefaExistente == null)
            {
                return NotFound(new { mensagem = "Tarefa não encontrada" });
            }
            _listaTarefas.Remove(tarefaExistente);
            return NoContent();
        }

    }
}
