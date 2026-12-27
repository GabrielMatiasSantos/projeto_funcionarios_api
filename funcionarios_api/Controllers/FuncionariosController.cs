using funcionarios_api.Dtos.Funcionario;
using funcionarios_api.Metodos_Extensao;
using funcionarios_api.Repositótios.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace funcionarios_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionariosController : ControllerBase
    {
        private readonly IFuncionarios _funcionarios;

        public FuncionariosController(IFuncionarios funcionarios)
        {
            _funcionarios = funcionarios;
        }


        
        [HttpGet("buscarFuncionarios")]
        [Authorize]
        public async Task<IActionResult> BuscarFuncionarios()
        {
            Resposta<List<FuncionarioPesquisarDto>> resposta = await _funcionarios.BuscarFuncionarios();

            return this.Retornos(resposta);
        }


        [HttpGet("buscarFuncionario/{id}")]
        [Authorize]
        public async Task<IActionResult> BuscarFuncionario(int id)
        {
            Resposta<FuncionarioPesquisarDto> resposta = await _funcionarios.BuscarFuncionario(id);

            return this.Retornos(resposta);
        }


        
        [HttpPost("registrarFuncionario")]
        [Authorize]
        public async Task<IActionResult> RegistrarFuncionario(FuncionarioRegistrarDto funcionario)
        {
            Resposta<List<FuncionarioPesquisarDto>> resposta = await _funcionarios.RegistrarFuncionario(funcionario);

            return this.Retornos(resposta);
        }


        
        [HttpPut("alterarFuncionario")]
        [Authorize]
        public async Task<IActionResult> AlterarFuncionario(FuncionarioAlterarDto funcionario)
        {
            Resposta<List<FuncionarioPesquisarDto>> resposta = await _funcionarios.AlterarFuncionario(funcionario);

            return this.Retornos(resposta);
        }


        
        [HttpDelete("excluirFuncionario/{id}")]
        [Authorize]
        public async Task<IActionResult> ExcluirFuncionario(int id)
        {
            Resposta<List<FuncionarioPesquisarDto>> resposta = await _funcionarios.ExcluirFuncionario(id);

            return this.Retornos(resposta);
        }
    }
}
