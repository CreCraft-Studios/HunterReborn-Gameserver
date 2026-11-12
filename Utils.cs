using CreCraftStudios.HunterReborn.Gameserver.Game.Animals;
using CreCraftStudios.HunterReborn.Gameserver.Game.Player;

namespace CreCraftStudios.HunterReborn.Gameserver
{
    public class Utils
    {
        public static bool TimeExpired(long time) { 
            DateTimeOffset expiry = DateTimeOffset.FromUnixTimeSeconds(time);
            return expiry <= DateTimeOffset.UtcNow;
        }

        public static ItemType GetItemType(int item_id) {
            HashSet<int> dogs = new (){ 501, 502, 503, 504, 505, 506, 469, 470, 473, 474, 622, 623, 624, 625, 842, 843, 844, 845, 887, 888 };

            if (dogs.Contains(item_id))
                return ItemType.DOG;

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
    }
}