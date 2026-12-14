using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public class PlaceItem : Event
    {
        public PlaceItem() : base(25){}

        public override async Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates)
        {
            ILogger logger = GameManager.Get().logger;

            if (json["item"] is not JsonValue _item || !_item.TryGetValue<string>(out _))
            {
                logger.LogWarning($"[PlaceItem] Got packet without item");
                return false;
            }

            if (json["direction_x"] is not JsonValue _x || !_x.TryGetValue<int>(out _))
            {
                logger.LogWarning($"[PlaceItem] Got packet without direction_x");
                return false;
            }

            if (json["direction_y"] is not JsonValue _y || !_y.TryGetValue<int>(out _))
            {
                logger.LogWarning($"[PlaceItem] Got packet without direction_y");
                return false;
            }

            if (json["direction_z"] is not JsonValue _z || !_z.TryGetValue<int>(out _))
            {
                logger.LogWarning($"[PlaceItem] Got packet without direction_z");
                return false;
            }

            if (json["position_x"] is not JsonValue _px || !_px.TryGetValue<int>(out _))
            {
                logger.LogWarning($"[PlaceItem] Got packet without position_x");
                return false;
            }

            if (json["position_y"] is not JsonValue _py || !_py.TryGetValue<int>(out _))
            {
                logger.LogWarning($"[PlaceItem] Got packet without position_y");
                return false;
            }

            if (json["position_z"] is not JsonValue _pz || !_pz.TryGetValue<int>(out _))
            {
                logger.LogWarning($"[PlaceItem] Got packet without position_z");
                return false;
            }

            string item_guid = json["item"]!.GetValue<string>();
            int dir_x = json["direction_x"]!.GetValue<int>();
            int dir_y = json["direction_y"]!.GetValue<int>();
            int dir_z = json["direction_z"]!.GetValue<int>();

            int pos_x = json["position_x"]!.GetValue<int>();
            int pos_y = json["position_y"]!.GetValue<int>();
            int pos_z = json["position_z"]!.GetValue<int>();

            Inventory inventory = profile.GetInventory();
            Item item = inventory.GetItem(item_guid);
            item.SetDirection(dir_x, dir_y, dir_z);
            item.SetPosition(pos_x, pos_y, pos_z);

#if DEBUG
            logger.LogDebug("[PlaceItem] Set item position and direction");
#endif
            return true;
        }
    }
}
