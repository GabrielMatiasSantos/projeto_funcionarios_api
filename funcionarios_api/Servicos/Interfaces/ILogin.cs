using funcionarios_api.Dtos.FuncionarioLogin;

namespace funcionarios_api.Repositótios.Interfaces
{
    public interface ILogin
    {
        Task<Resposta<string>> Login(LoginDto login);
    }
}
