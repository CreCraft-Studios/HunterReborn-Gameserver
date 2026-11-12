using CreCraftStudios.HunterReborn.Gameserver.Enums;

namespace CreCraftStudios.HunterReborn.Gameserver
{
    public class Animals
    {
        public static int GetAnimalIdIndex(AnimalId id) {
            switch (id) {
                case AnimalId.ARCTIC_FOX:
                case AnimalId.BISON:
                case AnimalId.SNOWSHOE_HARE:
                case AnimalId.SITKA_DEER:
                case AnimalId.NORTHERN_PINTAIL:
                case AnimalId.AMERICAN_BLACK_DUCK:
                case AnimalId.GADWALL:
                case AnimalId.POLAR_BEAR:
                    return ((int)id - 1);

                case AnimalId.WILLOW_PTARMIGAN:
                case AnimalId.ROCK_PTARMIGAN:
                case AnimalId.WHITE_TAILED_PTARMIGAN:
                case AnimalId.GREY_WOLF:
                case AnimalId.GRIZZLY_BEAR:
                case AnimalId.ROCKY_MOUNTAIN_ELK:
                case AnimalId.BIGHORN_SHEEP:
                case AnimalId.FERAL_GOAT:
                case AnimalId.DALL_SHEEP:
                case AnimalId.WATER_BUFFALO:
                case AnimalId.BOBCAT:
                case AnimalId.RUSA_DEER:
                case AnimalId.SAMBAR_DEER:
                case AnimalId.BANTENG:
                case AnimalId.MAGPIE_GOOSE:
                    return ((int)id - 3);

                case AnimalId.EURASIAN_LYNX:
                case AnimalId.WEREWOLF:
                case AnimalId.SNOW_GOOSE:
                case AnimalId.PUMA:
                case AnimalId.ROE_BIT:
                case AnimalId.AXIS_DEER:
                case AnimalId.FALLOW_DEER:
                    return ((int)id - 4);

                case AnimalId.WOOD_GROUSE:
                case AnimalId.WENDIGO:
                    return ((int)id - 5);

                case AnimalId.WHITETAIL_DEER_NON_TYPICAL:
                case AnimalId.MULE_DEER_NON_TYPICAL:
                    return ((int)id - 46);

                case AnimalId.BLACKTAIL_DEER_NON_TYPICAL:
                    return 56;

                default:
                    return (int)id;
            }
        }

        public static AnimalId GetAnimalIdFromIndex(int index) { 
            return (AnimalId)Enum.GetValues<AnimalId>().GetValue(index);
        }

        public static bool IsNonTypical(AnimalId id) {
            switch (id) {
                case AnimalId.WHITETAIL_DEER_NON_TYPICAL:
                case AnimalId.MULE_DEER_NON_TYPICAL:
                case AnimalId.BLACKTAIL_DEER_NON_TYPICAL:
                    return true;
                default: return false;
            }
        }

        public static AnimalId ConvertNonTypicalToTypical(AnimalId id) {
            if (id.Equals(AnimalId.WHITETAIL_DEER_NON_TYPICAL))
                return AnimalId.WHITETAIL_DEER_TYPICAL;
            else if (id.Equals(AnimalId.MULE_DEER_NON_TYPICAL))
                return AnimalId.MULE_DEER_TYPICAL;
            else if (id.Equals(AnimalId.BLACKTAIL_DEER_NON_TYPICAL))
                return AnimalId.BLACKTAIL_DEER_TYPICAL;

            return AnimalId.NONE;
        }
    }
}