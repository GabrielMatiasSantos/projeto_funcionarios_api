using Microsoft.Win32;

namespace funcionarios_api.Mensagens
{
    public static class FuncionariosLoginMensagens
    {
        public const string pesquisarFuncionarios = "Pesquisa de registros de login de funcionários feita com sucesso.";

        public const string pesquisarFuncionario = "Pesquisa de registro de login de funcionário feita com sucesso.";

        public const string loginInexistente = "Registro de login não encontrado.";

        public const string pesquisarEmail = "Este e-mail não corresponde a de nenhum funcionário.";

        public const string funcionarioDepartamento = "O funcionário precisa ser da administração para ter um registro de login.";

        public const string funcionarioRepetido = "Este funcionário já possui um registro de login.";

        public const string funcionarioRegistro = "Novo login registrado com sucesso.";

        public const string emailInvalido = "Este e-mail não corresponde a de nenhum funcionário.";

        public const string funcionarioAtualizacao = "Registro de login atualizado com sucesso";

        public const string funcionarioRemocao = "Registro de login removido com sucesso.";

        public const string AutenticacaoInvalida = "Informação de autenticação inválida";

        public const string Autenticacao = "Login feito com sucesso";
    }
}
