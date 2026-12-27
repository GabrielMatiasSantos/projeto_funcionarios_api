namespace funcionarios_api.Servicos.Interfaces
{
    public interface ILogs
    {
        Task Log(Exception erro);
    }
}
