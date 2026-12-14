using CreCraftStudios.HunterReborn.Gameserver.Game;
using CreCraftStudios.HunterReborn.Gameserver.Game.Animals;
using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using CreCraftStudios.HunterReborn.Gameserver.Security.Cryptography;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver
{
    public class Utils
    {
        public static bool TimeExpired(long time) {
            DateTimeOffset expiry = DateTimeOffset.FromUnixTimeSeconds(time);
            return expiry <= DateTimeOffset.UtcNow;
        }

        public static ItemType GetItemType(int item_id) {
            HashSet<int> dogs = new() { 501, 502, 503, 504, 505, 506, 469, 470, 473, 474, 622, 623, 624, 625, 842, 843, 844, 845, 887, 888 };
            HashSet<int> tree_stands = new() { 643, 613, 521, 120 };

            if (dogs.Contains(item_id))
                return ItemType.DOG;

            if (tree_stands.Contains(item_id))
                return ItemType.TREE_STAND;

            return ItemType.ITEM;
        }

        public static float INCH = 25.4f;
        public static float POUNDS = 453.59237f;

        public static float Round(float value) {
            return (float)Math.Round(value, 4);
        }

        public static IResult ReturnError() {
            return Results.Content("{\"updates\": [], \"err\": 1}", "application/json");
        }

        public static int GetSmallestCircumference(Animal.Antler antler) {
            int value = antler.GetCircumferenceH1() < antler.GetCircumferenceH2() ? antler.GetCircumferenceH1() : antler.GetCircumferenceH2();
            int value2 = antler.GetCircumferenceH3() < antler.GetCircumferenceH4() ? antler.GetCircumferenceH3() : antler.GetCircumferenceH4();

            return value < value2 ? value : value2;
        }

        public static int GetSpanPoints(float ratio) {
            if (ratio < 0.6f)
                return 0;

            if (ratio < 0.7)
                return 1;

            if (ratio < 0.8)
                return 2;

            return 3;
        }

        public static bool IsJsonKeyValueNotValid<T>(JsonObject json, string key, out T t, [CallerFilePath] string caller = "") {
            t = default;
            bool notValid = (json[key] is not JsonValue _value || !_value.TryGetValue<T>(out t));

            if (notValid) {
                string className = Path.GetFileNameWithoutExtension(caller);
                GameManager.Get().logger.LogWarning($"[{className}] {key} is not valid or is null");
            }

            return notValid;
        }

        public static bool IsJsonKeyValueNotValid<T>(JsonObject json, string key, [CallerFilePath] string caller = "") {
            return IsJsonKeyValueNotValid<T>(json, key, out _);
        }

        public static bool IsAPIServerTokenNotVerified(HttpContext ctx) {
            string token = ctx.Request.Headers["Authorization"].FirstOrDefault();
            ILogger logger = GameManager.Get().logger;
            if (token == null)
            {
#if DEBUG
                logger.LogDebug("token is null");
#endif
                return true;
            }

            if (!token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
#if DEBUG
                logger.LogDebug("Token doesn't start with 'Bearer '");
#endif
                return true;
            }

            token = token.Substring(7).Trim();
            if (string.IsNullOrWhiteSpace(token))
            {
#if DEBUG
                logger.LogDebug("Empty token after substring");
#endif
                return true;
            }

            string? storedHashedToken = AppConfig.config.GetValue<string>("Requests:hash");
            if (storedHashedToken == null) {
                logger.LogWarning("appsettings.json is missing Requests:hash value");
                return true;
            }

            string tokenHash = Hash.SHA256(token);

            byte[] storedHashBytes;
            byte[] providedHashBytes;

            try
            {
                storedHashBytes = Convert.FromHexString(storedHashedToken);
                providedHashBytes = Convert.FromHexString(tokenHash);

                if (storedHashBytes.Length != 32 || providedHashBytes.Length != 32)
                {
#if DEBUG
                    logger.LogDebug($"byte length doesn't equal 32. stored: {storedHashBytes.Length} | provided: {providedHashBytes.Length}");
#endif
                    return true;
                }
            }
            catch (FormatException err) {
                logger.LogError(err, "Hash format incorrect");
                return true;
            }

            if (!CryptographicOperations.FixedTimeEquals(storedHashBytes, providedHashBytes))
            {
                logger.LogCritical("Game Server got a request at an endpoint that failed key checks.");
                return true;
            }

            return false;
        }
    }
}