using funcionarios_api.Dtos.Funcionario;

namespace funcionarios_api.Repositótios.Interfaces
{
    public interface IFuncionarios
    {
        Task<Resposta<List<FuncionarioPesquisarDto>>> BuscarFuncionarios();

        Task<Resposta<FuncionarioPesquisarDto>> BuscarFuncionario(int id);

        Task<Resposta<List<FuncionarioPesquisarDto>>> RegistrarFuncionario(FuncionarioRegistrarDto funcionario);

        Task<Resposta<List<FuncionarioPesquisarDto>>> AlterarFuncionario(FuncionarioAlterarDto funcionario);

        Task<Resposta<List<FuncionarioPesquisarDto>>> ExcluirFuncionario(int id);
    }
}
