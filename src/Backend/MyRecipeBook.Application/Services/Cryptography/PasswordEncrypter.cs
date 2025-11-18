using System.Security.Cryptography;
using System.Text;

namespace MyRecipeBook.Application.Services.Cryptography
{
    public class PasswordEncrypter
    {
        public string Encrypt(string password)
        {
            var secretString = "ABC";

            var passwordWithSecret = $"{password}{secretString}";
            var bytes = Encoding.UTF8.GetBytes(passwordWithSecret);
            var hashBytes = SHA512.HashData(bytes);

            return StringBytes(hashBytes);
        }

        private static string StringBytes(byte[] bytes)
        {
            var sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                var hex = b.ToString("x2");
                sb.Append(hex);
            }

            return sb.ToString();
        }
    }
}
