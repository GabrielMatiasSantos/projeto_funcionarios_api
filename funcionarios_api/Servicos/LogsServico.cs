using funcionarios_api.Servicos.Interfaces;

namespace funcionarios_api.Servicos
{
    public class LogsServico : ILogs
    {
        public async Task Log(Exception erro)
        {
            string projeto = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"../../.."));

            string diretorio = Path.Combine(projeto, "Logs de erro");

            string arquivo = $"Log de erro ({DateTime.Now:yyyy-MM-dd_HH-mm-ss}).log";

            if (!Directory.Exists(diretorio))
            {
                Directory.CreateDirectory(diretorio);
            }

            string caminho = Path.Combine(diretorio, arquivo);

            using (StreamWriter arquivoLog = new StreamWriter(caminho, true))
            {
                await arquivoLog.WriteLineAsync("Mensagem do erro:");
                await arquivoLog.WriteLineAsync();
                await arquivoLog.WriteLineAsync(erro.Message);
                await arquivoLog.WriteLineAsync();
                await arquivoLog.WriteLineAsync();
                await arquivoLog.WriteLineAsync("Método onde o erro ocorreu:");
                await arquivoLog.WriteLineAsync();
                await arquivoLog.WriteLineAsync(erro.TargetSite?.ToString());
                await arquivoLog.WriteLineAsync();
                await arquivoLog.WriteLineAsync();
                await arquivoLog.WriteLineAsync("Parte do código onde o erro ocorreu:");
                await arquivoLog.WriteLineAsync();
                await arquivoLog.WriteLineAsync(erro.StackTrace);
                await arquivoLog.WriteLineAsync();
                await arquivoLog.WriteLineAsync();
            }
        }        
    }
}
