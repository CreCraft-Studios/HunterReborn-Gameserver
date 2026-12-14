using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public class SetItemSlot : Event
    {
        public SetItemSlot() : base(8){}

        public override async Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates)
        {
            ILogger logger = GameManager.Get().logger;

            /*if (json["item"] is not JsonValue _item || !_item.TryGetValue<string>(out _)) {
                logger.LogWarning("[SetItemSlot] item is not valid or is null");
                return false;
            }

            if (json["slot"] is not JsonValue _slot || !_slot.TryGetValue<int>(out _))
            {
                logger.LogWarning("[SetItemSlot] slot is not valid or is null");
                return false;
            }*/

            if (Utils.IsJsonKeyValueNotValid<string>(json, "item") ||
                Utils.IsJsonKeyValueNotValid<int>(json, "slot"))
                return false;

            Session? session = GameManager.Get().GetSessionFromProfile(profile);
            if (session == null)
                return false;

            string item_guid = json["item"]!.GetValue<string>();
            int slot = json["slot"]!.GetValue<int>();

            Inventory inventory = profile.GetInventory();
            Item item = inventory.GetItem(item_guid);
            item.SetSlot(slot);

#if DEBUG
            logger.LogDebug($"[SetItemSlot] Set item {item_guid} to slot {slot}");
#endif

            if (slot != 23) {
                item.ClearDirection();
                item.ClearPosition();
                item.GetMetaData().Remove("reserve");

                ItemType type = item.GetType();
                if (type == ItemType.TREE_STAND)
                {
                    item.GetMetaData().Remove("tree_shape_key");
                    item.GetMetaData().Remove("tree_shape_position_x");
                    item.GetMetaData().Remove("tree_shape_position_y");
                    item.GetMetaData().Remove("tree_shape_position_z");
                }
            } else item.GetMetaData()["reserve"] = (int)session.RESERVE;


            item.MarkForUpdate();

            return await profile.GetInventory().QueueUpdate(session);
        }
    }
}