namespace funcionarios_api
{
    public class Resposta<T> where T: class
    {
        public T? Dados { get; set; }

        public bool Pesquisa { get; set; }

        public bool Catch { get; set; }

        public string Mensagem { get; set; }

        
        private Resposta()
        {
            this.Dados = null;
            this.Pesquisa = false;
            this.Catch = true;
            this.Mensagem = "Ocorreu uma falha no processamento da requisição";
        }

        private Resposta(string mensagem, bool pesquisa)
        {
            this.Dados = null;
            this.Pesquisa = pesquisa;
            this.Catch = false;
            this.Mensagem = mensagem;
        }

        private Resposta(T dados, string mensagem)
        {
            Dados = dados;
            Pesquisa = false;
            Catch = false;
            Mensagem = mensagem;
        }

        public static Resposta<T> Sucesso(T dados, string mensagem)
        {
            return new Resposta<T>(dados, mensagem);
        }

        public static Resposta<T> Falha(string mensagem)
        {
            return new Resposta<T>(mensagem, false);
        }

        public static Resposta<T> FalhaPesquisa(string mensagem)
        {
            return new Resposta<T>(mensagem, true);
        }

        public static Resposta<T> FalhaCatch()
        {
            return new Resposta<T>();
        }
    }
}
