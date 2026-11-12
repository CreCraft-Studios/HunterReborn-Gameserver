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