using funcionarios_api.Banco_de_dados;
using funcionarios_api.Dtos;
using funcionarios_api.Dtos.FuncionarioLogin;
using funcionarios_api.Enumeradores;
using funcionarios_api.Mensagens;
using funcionarios_api.Models;
using funcionarios_api.Repositótios.Interfaces;
using funcionarios_api.Servicos.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace funcionarios_api.Repositótios
{
    public class FuncionariosLoginServico : IFuncionariosLogin
    {
        private readonly FuncionariosContext _funcionarios;
        private readonly ILogs _log;

        public FuncionariosLoginServico(FuncionariosContext funcionarios, ILogs log)
        {
            _funcionarios = funcionarios;
            _log = log;
        }

        public async Task<List<FuncionarioLoginPesquisarDto>> ListarFuncionarios()
        {
            List<FuncionarioLoginModel> funcionarios = await _funcionarios.Funcionarios_login.ToListAsync();

            List<FuncionarioLoginPesquisarDto> funcionarios2 = new List<FuncionarioLoginPesquisarDto>();

            foreach (FuncionarioLoginModel funcionario in funcionarios)
            {
                funcionarios2.Add(new FuncionarioLoginPesquisarDto(funcionario.Id, funcionario.Nome, funcionario.Email, funcionario.SenhaSalt, funcionario.SenhaHash));
            }

            return funcionarios2;
        }

        public async Task<Resposta<List<FuncionarioLoginPesquisarDto>>> BuscarFuncionariosLogin()
        {
            Resposta<List<FuncionarioLoginPesquisarDto>> resposta;

            try
            {
                List<FuncionarioLoginPesquisarDto> funcionarios = await ListarFuncionarios();

                resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.Sucesso(funcionarios, "Pesquisa de registros de login de funcionários feita com sucesso.");
            }
            catch(Exception erro) 
            {
                await _log.Log(erro);

                resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<FuncionarioLoginPesquisarDto>> BuscarFuncionarioLogin(int id)
        {
            Resposta<FuncionarioLoginPesquisarDto> resposta;

            try
            {
                FuncionarioLoginModel? funcionario = await _funcionarios.Funcionarios_login.FirstOrDefaultAsync(func => func.Id == id);

                if (funcionario == null)
                {
                    resposta = Resposta<FuncionarioLoginPesquisarDto>.FalhaPesquisa(FuncionariosLoginMensagens.loginInexistente);
                }
                else
                {
                    FuncionarioLoginPesquisarDto funcionarios2 = new FuncionarioLoginPesquisarDto(funcionario.Id, funcionario.Nome, funcionario.Email, funcionario.SenhaSalt, funcionario.SenhaHash);

                    resposta = Resposta<FuncionarioLoginPesquisarDto>.Sucesso(funcionarios2, FuncionariosLoginMensagens.pesquisarFuncionario);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<FuncionarioLoginPesquisarDto>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<FuncionarioLoginPesquisarDto>>> RegistrarFuncionarioLogin(FuncionarioLoginRegistrarDto login)
        {
            Resposta<List<FuncionarioLoginPesquisarDto>> resposta;

            try
            {
                FuncionarioModel? funcionarioLogin = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Email == login.Email);

                if (funcionarioLogin == null) 
                {
                    resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.Falha(FuncionariosMensagens.funcionarioInexistente);
                }
                else 
                {
                    int departamento = (int)funcionarioLogin.Departamento;
                                      
                    if (departamento != 1)
                    {
                        resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.Falha(FuncionariosLoginMensagens.funcionarioDepartamento);
                    }
                    else
                    {
                        FuncionarioLoginModel? funcionarioLogin2 = await _funcionarios.Funcionarios_login.FirstOrDefaultAsync(func => func.Email == funcionarioLogin.Id);

                        if (funcionarioLogin2 != null)
                        {
                            resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.Falha(FuncionariosLoginMensagens.funcionarioRepetido);
                        }
                        else
                        {
                            SenhaDto senha = CriptografiaHelper.GerarSenhaHash(login.Senha);

                            FuncionarioLoginModel funcionarioLoginRegistrar = new FuncionarioLoginModel(funcionarioLogin.Id, funcionarioLogin.Id, senha.Salt!, senha.Senha);

                            _funcionarios.Funcionarios_login.Add(funcionarioLoginRegistrar);

                            await _funcionarios.SaveChangesAsync();

                            List<FuncionarioLoginPesquisarDto> funcionarios2 = await ListarFuncionarios();

                            resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.Sucesso(funcionarios2, FuncionariosLoginMensagens.funcionarioRegistro);
                        }
                    }
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<FuncionarioLoginPesquisarDto>>> AlterarFuncionarioLogin(FuncionarioLoginAlterarDto login)
        {
            Resposta<List<FuncionarioLoginPesquisarDto>> resposta;

            try
            {
                FuncionarioModel? funcionario = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Email == login.Email);

                if (funcionario == null)
                {
                    resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.FalhaPesquisa(FuncionariosMensagens.funcionarioInexistente);
                }
                else
                {
                    int departamento = (int)funcionario.Departamento;

                    if (departamento != 1)
                    {
                        resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.Falha(FuncionariosLoginMensagens.funcionarioDepartamento);
                    }
                    else
                    {
                        FuncionarioLoginModel? funcionarioLogin = await _funcionarios.Funcionarios_login.FirstOrDefaultAsync(func => func.Email == funcionario.Id);

                        if (funcionarioLogin == null)
                        {
                            resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.Falha(FuncionariosLoginMensagens.loginInexistente);
                        }
                        else
                        {
                            SenhaDto senha = CriptografiaHelper.GerarSenhaHash(login.Senha);

                            funcionarioLogin.SenhaSalt = senha.Salt!;
                            funcionarioLogin.SenhaHash = senha.Senha;

                            await _funcionarios.SaveChangesAsync();

                            List<FuncionarioLoginPesquisarDto> funcionarios = await ListarFuncionarios();

                            resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.Sucesso(funcionarios, FuncionariosLoginMensagens.funcionarioAtualizacao);
                        }
                    }
                }
            }
            catch(Exception erro) 
            {
                await _log.Log(erro);

                resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }      

        public async Task<Resposta<List<FuncionarioLoginPesquisarDto>>> ExcluirFuncionarioLogin(int id)
        {
            Resposta<List<FuncionarioLoginPesquisarDto>> resposta;

            try
            {
                FuncionarioLoginModel? loginRemover = await _funcionarios.Funcionarios_login.FirstOrDefaultAsync(func => func.Id == id);

                if (loginRemover == null)
                {
                    resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.FalhaPesquisa(FuncionariosLoginMensagens.loginInexistente);
                }
                else
                {
                    _funcionarios.Funcionarios_login.Remove(loginRemover);

                    await _funcionarios.SaveChangesAsync();

                    List<FuncionarioLoginPesquisarDto> funcionarios = await ListarFuncionarios();

                    resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.Sucesso(funcionarios, FuncionariosLoginMensagens.funcionarioRemocao);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<FuncionarioLoginPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }       
    }
}
