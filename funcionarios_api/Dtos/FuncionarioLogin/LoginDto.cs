using System.ComponentModel.DataAnnotations;

namespace funcionarios_api.Dtos.FuncionarioLogin
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Informe o e-mail do funcionário")]
        [EmailAddress]
        public required string Email { get; set; }

        
        [Required(ErrorMessage = "Informe a senha do funcionário")]
        
        public required string Senha { get; set; }
    }
}
