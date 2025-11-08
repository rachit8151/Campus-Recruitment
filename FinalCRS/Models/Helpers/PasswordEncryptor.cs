using System.Security.Cryptography;
using System.Text;

namespace FinalCRS.Controllers.Helpers
{
    public class PasswordEncryptor
    {
        public static string Encrypt(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var builder = new StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        internal static string Encrypt(object password)
        {
            throw new NotImplementedException();
        }
    }
}
