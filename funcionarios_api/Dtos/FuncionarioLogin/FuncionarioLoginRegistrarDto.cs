using System.ComponentModel.DataAnnotations;

namespace funcionarios_api.Dtos.FuncionarioLogin
{
    public class FuncionarioLoginRegistrarDto
    {
        [Required(ErrorMessage = "Informe o e-mail do funcionário")]
        [EmailAddress]
        public required string Email { get; set;}

        [Required(ErrorMessage = "Informe uma senha")]
        [MinLength(8, ErrorMessage = "A senha deve conter pelo menos 8 caracteres")]
        public required string Senha { get; set;}

        [Compare("Senha", ErrorMessage = "Falha na confirmação de senha")]
        public required string ConfirmarSenha { get; set; }
    }
}
