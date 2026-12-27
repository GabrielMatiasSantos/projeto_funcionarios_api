using funcionarios_api.Banco_de_dados;
using funcionarios_api.Dtos.Funcionario;
using funcionarios_api.Enumeradores;
using funcionarios_api.Mensagens;
using funcionarios_api.Models;
using funcionarios_api.Repositótios.Interfaces;
using funcionarios_api.Servicos.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace funcionarios_api.Repositótios
{
    public class FuncionariosServico : IFuncionarios
    {
        private readonly FuncionariosContext _funcionarios;
        private readonly ILogs _log;

        public FuncionariosServico(FuncionariosContext funcionarios, ILogs log)
        {
            _funcionarios = funcionarios;
            _log = log;
        }       
       

        private async Task<List<FuncionarioPesquisarDto>> ListarFuncionarios()
        {
            List<FuncionarioModel> funcionarios = await _funcionarios.Funcionarios.ToListAsync();

            List<FuncionarioPesquisarDto> funcionarios2 = new List<FuncionarioPesquisarDto>();

            foreach (FuncionarioModel funcionario in funcionarios)
            {
                funcionarios2.Add(new FuncionarioPesquisarDto(funcionario.Id, funcionario.Nome, funcionario.Cpf, funcionario.Telefone, funcionario.Email, funcionario.DataNascimento, funcionario.DataAdmissao, funcionario.Departamento));
            }

            return funcionarios2;
        }

        public async Task<Resposta<List<FuncionarioPesquisarDto>>> BuscarFuncionarios()
        {
            Resposta<List<FuncionarioPesquisarDto>> resposta;

            try
            {
                List<FuncionarioPesquisarDto> funcionarios = await ListarFuncionarios();

                resposta = Resposta<List<FuncionarioPesquisarDto>>.Sucesso(funcionarios, FuncionariosMensagens.funcionariosPesquisa);
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<FuncionarioPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<FuncionarioPesquisarDto>> BuscarFuncionario(int id)
        {
            Resposta<FuncionarioPesquisarDto> resposta;

            try
            {
                FuncionarioModel? funcionario = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Id == id);

                if (funcionario == null)
                {
                    resposta = Resposta<FuncionarioPesquisarDto>.FalhaPesquisa(FuncionariosMensagens.funcionarioInexistente);                   
                }
                else
                {
                    FuncionarioPesquisarDto funcionario2 = new FuncionarioPesquisarDto(funcionario.Id, funcionario.Nome, funcionario.Cpf, funcionario.Telefone, funcionario.Email, funcionario.DataNascimento, funcionario.DataAdmissao, funcionario.Departamento);                   

                    resposta = resposta = Resposta<FuncionarioPesquisarDto>.Sucesso(funcionario2, FuncionariosMensagens.funcionarioPesquisa);
                }
            }
            catch(Exception erro) 
            {
                await _log.Log(erro);

                resposta = Resposta<FuncionarioPesquisarDto>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<FuncionarioPesquisarDto>>> RegistrarFuncionario(FuncionarioRegistrarDto funcionario)
        {
            Resposta<List<FuncionarioPesquisarDto>> resposta;

            try
            {
                FuncionarioModel? funcionarioCpf = await  _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Cpf == funcionario.Cpf);               

                if (funcionarioCpf != null)
                {
                    resposta = Resposta<List<FuncionarioPesquisarDto>>.Falha(FuncionariosMensagens.funcionarioCpf);
                }
                else
                {
                    FuncionarioModel? funcionarioTelefone = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Telefone == funcionario.Telefone);

                    if (funcionarioTelefone != null)
                    {
                        resposta = Resposta<List<FuncionarioPesquisarDto>>.Falha(FuncionariosMensagens.funcionarioTelefone);
                    }
                    else
                    {
                        FuncionarioModel? funcionarioEmail = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Email == funcionario.Email);

                        if (funcionarioEmail != null)
                        {
                            resposta = Resposta<List<FuncionarioPesquisarDto>>.Falha(FuncionariosMensagens.funcionarioEmail);
                        }
                        else
                        {
                            DepartamentosEnum departamento = (DepartamentosEnum)funcionario.Departamento;

                            if (Enum.IsDefined(departamento) == false)
                            {
                                resposta = Resposta<List<FuncionarioPesquisarDto>>.Falha(FuncionariosMensagens.DepartamentoInexistente);
                            }
                            else
                            {
                                FuncionarioModel funcionarioRegistrar = new FuncionarioModel(funcionario.Nome, funcionario.Cpf, funcionario.Telefone, funcionario.Email, funcionario.DataNascimento, funcionario.DataAdmissao, funcionario.Departamento);

                                _funcionarios.Funcionarios.Add(funcionarioRegistrar);

                                await _funcionarios.SaveChangesAsync();

                                List<FuncionarioPesquisarDto> funcionarios2 = await ListarFuncionarios();

                                resposta = Resposta<List<FuncionarioPesquisarDto>>.Sucesso(funcionarios2, FuncionariosMensagens.funcionarioRegistro);
                            }
                        }
                    }
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<FuncionarioPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<FuncionarioPesquisarDto>>> AlterarFuncionario(FuncionarioAlterarDto funcionario)
        {
            Resposta<List<FuncionarioPesquisarDto>> resposta;

            try
            {
                FuncionarioModel? funcionarioAlterar = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Id == funcionario.Id);

                if (funcionarioAlterar == null)
                {
                    resposta = Resposta<List<FuncionarioPesquisarDto>>.FalhaPesquisa(FuncionariosMensagens.funcionarioInexistente);
                }
                else
                {
                    FuncionarioModel? funcionarioCpf = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Cpf == funcionario.Cpf && func.Id != funcionario.Id);

                    if (funcionarioCpf != null)
                    {
                        resposta = Resposta<List<FuncionarioPesquisarDto>>.Falha(FuncionariosMensagens.funcionarioCpf);
                    }
                    else
                    {
                        FuncionarioModel? funcionarioTelefone = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Telefone == funcionario.Telefone && func.Id != funcionario.Id);

                        if (funcionarioTelefone != null)
                        {
                            resposta = Resposta<List<FuncionarioPesquisarDto>>.Falha(FuncionariosMensagens.funcionarioTelefone);
                        }
                        else
                        {
                            FuncionarioModel? funcionarioEmail = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Email == funcionario.Email && func.Id != funcionario.Id);

                            if (funcionarioEmail != null)
                            {
                                resposta = Resposta<List<FuncionarioPesquisarDto>>.Falha(FuncionariosMensagens.funcionarioEmail);
                            }
                            else
                            {
                                DepartamentosEnum departamento = (DepartamentosEnum)funcionario.Departamento;

                                if (Enum.IsDefined(departamento) == false)
                                {
                                    resposta = Resposta<List<FuncionarioPesquisarDto>>.Falha(FuncionariosMensagens.DepartamentoInexistente);
                                }
                                else
                                {
                                    funcionarioAlterar.Nome = funcionario.Nome;
                                    funcionarioAlterar.Cpf = funcionario.Cpf;
                                    funcionarioAlterar.Telefone = funcionario.Telefone;
                                    funcionarioAlterar.Email = funcionario.Email;
                                    funcionarioAlterar.DataNascimento = funcionario.DataNascimento;
                                    funcionarioAlterar.DataAdmissao = funcionario.DataAdmissao;
                                    funcionarioAlterar.Departamento = funcionario.Departamento;

                                    await _funcionarios.SaveChangesAsync();

                                    List<FuncionarioPesquisarDto> funcionarios2 = await ListarFuncionarios();

                                    resposta = Resposta<List<FuncionarioPesquisarDto>>.Sucesso(funcionarios2, FuncionariosMensagens.funcionarioAtualizacao);
                                }
                            }
                        }
                    }
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<FuncionarioPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<FuncionarioPesquisarDto>>> ExcluirFuncionario(int id)
        {
            Resposta <List<FuncionarioPesquisarDto>> resposta;

            try
            {
                FuncionarioModel? funcionarioRemover = await _funcionarios.Funcionarios.FirstOrDefaultAsync(func => func.Id == id);

                if (funcionarioRemover == null)
                {
                    resposta = Resposta<List<FuncionarioPesquisarDto>>.FalhaPesquisa(FuncionariosMensagens.funcionarioInexistente);
                }
                else
                {
                    if (Convert.ToInt32(funcionarioRemover.Departamento) == 1)
                    {
                        FuncionarioLoginModel? funcionarioLoginRemover = await _funcionarios.Funcionarios_login.FirstOrDefaultAsync(func => func.Nome == funcionarioRemover.Id);

                        if (funcionarioLoginRemover != null)
                        {
                            _funcionarios.Funcionarios_login.Remove(funcionarioLoginRemover);
                        }
                    }

                    _funcionarios.Funcionarios.Remove(funcionarioRemover);

                    await _funcionarios.SaveChangesAsync();

                    List<FuncionarioPesquisarDto> funcionarios = await ListarFuncionarios();

                    resposta = Resposta<List<FuncionarioPesquisarDto>>.Sucesso(funcionarios, FuncionariosMensagens.funcionarioRemocao);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<FuncionarioPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }       
    }
}
