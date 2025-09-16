using Microsoft.AspNetCore.Mvc;

namespace Api_Tarefas.Controllers
{
    [Route("/")]
    [ApiController]
    public class PrincipalController : ControllerBase
    {
        [HttpGet]
        public IActionResult Principal()
        {
            var resultado = new { situacao = "ok", mensagem = "Api Serviço", data = DateTime.Now };
            return Ok(resultado);

        }

        [HttpGet("/Autor")]
        public IActionResult Autor()
        {
            var dados = new { nome = "Cleverson Alvarenga", email = "cleber@cleversondutra.info", telefone = "69-992195035" };
            return Ok(dados);
        }

    }
}
