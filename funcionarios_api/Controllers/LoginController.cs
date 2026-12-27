using funcionarios_api.Banco_de_dados;
using funcionarios_api.Dtos.FuncionarioLogin;
using funcionarios_api.Metodos_Extensao;
using funcionarios_api.Repositótios;
using funcionarios_api.Repositótios.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace funcionarios_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILogin _login;

        public LoginController(ILogin login)
        {
            _login = login;
        }


        
        [HttpPost("FuncionárioLogin")]

        public async Task<IActionResult> Login([FromBody]LoginDto login)
        {
            Resposta<string> resposta = await _login.Login(login);

            return this.Retornos(resposta);
        }
    }
}
