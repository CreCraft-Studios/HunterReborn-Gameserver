using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public class ConsumeItem : Event
    {
        public ConsumeItem() : base(6)
        {
        }

        public override async Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates)
        {
            string? item_guid = json["item"]?.GetValue<string>();

            //No point in performing an update if the item's GUID is null.
            //If it's value is 0-3 then don't perform an update as these are the default free ammo the player always get's supplied with
            if (string.IsNullOrEmpty(item_guid) ||
                item_guid == "0" ||
                item_guid == "1" ||
                item_guid == "2" ||
                item_guid == "3" ||
                item_guid=="4")
                return true;

            int? qty = json["quantity"]?.GetValue<int>();

            if (String.IsNullOrEmpty(item_guid) || qty == null)
                return false;

            Inventory inventory = profile.GetInventory();
            Item item = inventory.GetItem(item_guid);
            item.Consume(qty);
            item.MarkForUpdate();
            return await inventory.QueueUpdate(GameManager.Get().GetSessionFromProfile(profile));
        }
    }
}