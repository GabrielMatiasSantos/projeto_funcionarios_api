using funcionarios_api.Dtos;
using funcionarios_api.Repositótios.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace funcionarios_api
{
    public static class CriptografiaHelper
    {
        public static SenhaDto GerarSenhaHash(string senha)
        {
            using (RandomNumberGenerator numerosAleatorios = RandomNumberGenerator.Create())
            {
                byte[] senhaSalt = new byte[20];

                numerosAleatorios.GetBytes(senhaSalt);

                byte[] senha2 = Encoding.UTF8.GetBytes(senha);

                byte[] senhaComSalt = new byte[senha2.Length + 20];

                senhaComSalt = senha2.Concat(senhaSalt).ToArray();

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] senhaHash = sha256.ComputeHash(senhaComSalt);

                    string senhaHashHexadecimal = Convert.ToHexString(senhaHash);

                    return new SenhaDto(senhaSalt, senhaHashHexadecimal);
                }
            }          
        }

        public static SenhaDto Validacao(string senha, byte[] salt)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] senha2 = Encoding.UTF8.GetBytes(senha);

                byte[] senhaComSalt = new byte[senha.Length + 20];

                senhaComSalt = senha2.Concat(salt).ToArray();

                byte[] senhaHash = sha256.ComputeHash(senhaComSalt);

                string senhaHashHexadecimal = Convert.ToHexString(senhaHash);

                return new SenhaDto(senhaHashHexadecimal);
            }
        }
    }
}
