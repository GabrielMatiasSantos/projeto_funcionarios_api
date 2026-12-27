using funcionarios_api.Enumeradores;
using System.ComponentModel.DataAnnotations;

namespace funcionarios_api.Dtos.Funcionario
{
    public class FuncionarioAlterarDto
    {
        [Required(ErrorMessage = "Informe o id do funcionário")]
        public int Id { get; set; }


        [Required(ErrorMessage = "Informe o nome do funcionário")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "Informe o CPF do funcionário")]
        [StringLength(14, MinimumLength = 14, ErrorMessage = "CPF informado incorretamente")]
        public required string Cpf { get; set; }

        [Required(ErrorMessage = "Informe o telefone do funcionário")]
        [StringLength(14, MinimumLength = 14, ErrorMessage = "Telefone informado incorretamente")]
        [Phone]
        public required string Telefone { get; set; }

        [Required(ErrorMessage = "Informe o e-mail do funcionário")]
        [EmailAddress]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Informe a data de nascimento do funcionário")]
        public DateOnly DataNascimento { get; set; }

        [Required(ErrorMessage = "Informe a data de admissão do funcionário")]
        public DateOnly DataAdmissao { get; set; }

        [Required(ErrorMessage = "Informe o departamento do funcionário")]
        public DepartamentosEnum Departamento { get; set; }
    }
}
