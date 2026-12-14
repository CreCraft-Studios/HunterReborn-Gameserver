using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public class EditItemMetaData : Event
    {
        public EditItemMetaData() : base(23) { }

        public override async Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates)
        {
            ILogger logger = GameManager.Get().logger;

            if (Utils.IsJsonKeyValueNotValid<string>(json, "item"))
                return false;

            if (json["metadata"] is not JsonObject) {
                logger.LogWarning("[EditItemMetaData] metadata is not valid or is null");
                return false;
            }

            

            string item_guid = json["item"]!.GetValue<string>();

            Inventory inventory = profile.GetInventory();
            Item item = inventory.GetItem(item_guid);
            ItemType type = item.GetType();

            switch (type) {
                case ItemType.TREE_STAND:
                    return this.HandleTreeStand(item, json["metadata"]!.AsObject(), updates);
            }

            return true;
        }

        private bool HandleTreeStand(Item item, JsonObject metadata, JsonArray updates) {
            if (Utils.IsJsonKeyValueNotValid<int>(metadata, "tree_shape_key") ||
                Utils.IsJsonKeyValueNotValid<int>(metadata, "tree_shape_position_x") ||
                Utils.IsJsonKeyValueNotValid<int>(metadata, "tree_shape_position_y") ||
                Utils.IsJsonKeyValueNotValid<int>(metadata, "tree_shape_position_z"))
                return false;

            item.GetMetaData()["tree_shape_key"] = metadata["tree_shape_key"]!.GetValue<int>();
            item.GetMetaData()["tree_shape_position_x"] = metadata["tree_shape_position_x"]!.GetValue<int>();
            item.GetMetaData()["tree_shape_position_y"] = metadata["tree_shape_position_y"]!.GetValue<int>();
            item.GetMetaData()["tree_shape_position_z"] = metadata["tree_shape_position_z"]!.GetValue<int>();

            item.MarkForUpdate();
            return true;
        }
    }
}
