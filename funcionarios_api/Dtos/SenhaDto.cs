namespace funcionarios_api.Dtos
{
    public class SenhaDto
    {
        public byte[]? Salt {  get; set; }

        public  string Senha { get; set; }

        public SenhaDto(string senha)
        {
            Senha = senha;
        }

        public SenhaDto(byte[] salt, string senha)
        {
            Salt = salt;
            Senha = senha;
        }
    }
}
