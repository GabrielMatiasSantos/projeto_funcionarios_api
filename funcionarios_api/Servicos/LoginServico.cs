using funcionarios_api.Banco_de_dados;
using funcionarios_api.Dtos;
using funcionarios_api.Dtos.FuncionarioLogin;
using funcionarios_api.Mensagens;
using funcionarios_api.Models;
using funcionarios_api.Repositótios.Interfaces;
using funcionarios_api.Servicos.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace funcionarios_api.Repositótios
{
    public class LoginServico : ILogin
    {
        private readonly FuncionariosContext _funcionarios;
        private readonly ILogs _log;
        private readonly IConfiguration _config;

        public LoginServico(FuncionariosContext funcionarios, IConfiguration config, ILogs log)
        {
            _funcionarios = funcionarios;
            _log = log;
            _config = config;
        }


        public async Task<Resposta<string>> Login(LoginDto login)
        {
            Resposta<string> resposta;

            try
            {
                FuncionarioModel? funcionarioEmail = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Email == login.Email);
                                          
                if (funcionarioEmail == null)
                {
                    resposta = Resposta<string>.FalhaPesquisa(FuncionariosLoginMensagens.AutenticacaoInvalida);
                }
                else 
                {
                    FuncionarioLoginModel? funcionarioLogin = await _funcionarios.Funcionarios_login.FirstOrDefaultAsync(func => func.Nome == funcionarioEmail.Id);

                    if (funcionarioLogin == null)
                    {
                        resposta = Resposta<string>.FalhaPesquisa(FuncionariosLoginMensagens.AutenticacaoInvalida);
                    }
                    else
                    {
                        SenhaDto senha = CriptografiaHelper.Validacao(login.Senha, funcionarioLogin.SenhaSalt);

                        if (senha.Senha != funcionarioLogin.SenhaHash)
                        {
                            resposta = Resposta<string>.Falha(FuncionariosLoginMensagens.AutenticacaoInvalida);
                        }
                        else
                        {
                            List<Claim> dadosFuncionario = new List<Claim>()
                            {
                               new Claim("Nome", funcionarioEmail.Nome),
                               new Claim("CPF", funcionarioEmail.Cpf),
                               new Claim("E-mail", funcionarioEmail.Email)
                            };


                            SymmetricSecurityKey chaveDeSegurança = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_config.GetSection("AppSettings:Token").Value!));

                            SigningCredentials credenciais = new SigningCredentials(chaveDeSegurança, SecurityAlgorithms.HmacSha256Signature);

                            JwtSecurityToken chaveJwt = new JwtSecurityToken
                            (
                               claims: dadosFuncionario,
                               expires: DateTime.Now.AddHours(1),
                               signingCredentials: credenciais
                            );

                            string token = new JwtSecurityTokenHandler().WriteToken(chaveJwt);

                            resposta = Resposta<string>.Sucesso(token, FuncionariosLoginMensagens.Autenticacao);
                        }
                    }
                }                                
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<string>.FalhaCatch();
            }

            return resposta;
        }
    }
}
