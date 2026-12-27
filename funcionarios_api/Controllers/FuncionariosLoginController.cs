using funcionarios_api.Dtos.FuncionarioLogin;
using funcionarios_api.Metodos_Extensao;
using funcionarios_api.Repositótios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace funcionarios_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionariosLoginController : ControllerBase
    {
        private readonly IFuncionariosLogin _funcionarios;
       
        public FuncionariosLoginController(IFuncionariosLogin funcionarios)
        {
            _funcionarios = funcionarios;
        }


        
        [HttpGet("buscarLoginFuncionarios")]
        [Authorize]
        public async Task<IActionResult> BuscarFuncionariosLogin()
        {
            Resposta<List<FuncionarioLoginPesquisarDto>> resposta = await _funcionarios.BuscarFuncionariosLogin();

            return this.Retornos(resposta);
        }


        
        [HttpGet("buscarLoginFuncionario/{id}")]
        [Authorize]
        public async Task<IActionResult> BuscarFuncionarioLogin(int id)
        {
            Resposta<FuncionarioLoginPesquisarDto> resposta = await _funcionarios.BuscarFuncionarioLogin(id);

            return this.Retornos(resposta);
        }


        
        [HttpPost("registrarLoginFuncionario")]
        [Authorize]
        public async Task<IActionResult> RegistrarFuncionarioLogin(FuncionarioLoginRegistrarDto funcionario)
        {
            Resposta<List<FuncionarioLoginPesquisarDto>> resposta = await _funcionarios.RegistrarFuncionarioLogin(funcionario);

            return this.Retornos(resposta);
        }


        
        [HttpPut("alterarLoginFuncionario")]
        [Authorize]
        public async Task<IActionResult> AlterarFuncionarioLogin(FuncionarioLoginAlterarDto funcionario)
        {
            Resposta<List<FuncionarioLoginPesquisarDto>> resposta = await _funcionarios.AlterarFuncionarioLogin(funcionario);

            return this.Retornos(resposta);
        }


        
        [HttpPut("excluirLoginFuncionario/{id}")]
        [Authorize]
        public async Task<IActionResult> ExcluirFuncionarioLogin(int id)
        {
            Resposta<List<FuncionarioLoginPesquisarDto>> resposta = await _funcionarios.ExcluirFuncionarioLogin(id);

            return this.Retornos(resposta);
        }
    }
}
