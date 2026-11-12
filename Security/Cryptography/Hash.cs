using cry = System.Security.Cryptography;
using System.Text;

namespace CreCraftStudios.HunterReborn.Gameserver.Security.Cryptography
{
    public class Hash
    {
        public static string SHA256(string input)
        {
            using cry.SHA256 sha256 = cry.SHA256.Create();

            byte[] bytes = Encoding.UTF8.GetBytes(input);
            byte[] hash = sha256.ComputeHash(bytes);

            return Convert.ToHexString(hash);
        }
    }
}