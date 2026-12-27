using funcionarios_api.Banco_de_dados;
using funcionarios_api.Dtos.FuncionarioLogin;


namespace funcionarios_api.Repositótios.Interfaces
{
    public interface IFuncionariosLogin
    {
        Task<Resposta<List<FuncionarioLoginPesquisarDto>>> BuscarFuncionariosLogin();

        Task<Resposta<FuncionarioLoginPesquisarDto>> BuscarFuncionarioLogin(int id);

        Task<Resposta<List<FuncionarioLoginPesquisarDto>>> RegistrarFuncionarioLogin(FuncionarioLoginRegistrarDto login);

        Task<Resposta<List<FuncionarioLoginPesquisarDto>>> AlterarFuncionarioLogin(FuncionarioLoginAlterarDto login);

        Task<Resposta<List<FuncionarioLoginPesquisarDto>>> ExcluirFuncionarioLogin(int id);
    }
}
