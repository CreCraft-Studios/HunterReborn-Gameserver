using static CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Animal;

namespace CreCraftStudios.HunterReborn.Gameserver.Extensions
{
    public static class ListExtension
    {
        public static T Get<T>(this List<T> list, int index) {
            if (index >= list.Count) {
                if (typeof(T) == typeof(Points))
                    return (T)(object)new Points(0, index);
                else return default;
            }

            return list[index];
        }
    }
}