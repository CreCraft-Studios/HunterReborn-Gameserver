using CreCraftStudios.HunterReborn.Gameserver.Enums;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Player
{
    public class Item
    {
        private ItemType type;

        public readonly int item_id;

        public readonly string guid;

        private int? units;

        private HashSet<string> extraDataToRemove = new();
        private HashSet<string> metadataToRemove = new();

        private JsonObject metadata = new();
        private JsonObject? direction = null;
        private JsonObject? position = null;

        private bool beenEdited = false;

        private int slot = -1;

        public Item(ItemType type, int item_id, string guid, int? units) {
            this.type = type;
            this.item_id = item_id;
            this.guid = guid;
            this.units = units;
        }

        public JsonObject? GetDirection() => this.direction;
        public JsonObject? GetPosition() => this.position;

        public void SetDirection(int x, int y, int z)
        {
            this.direction = new JsonObject
            {
                ["x"] = x,
                ["y"] = y,
                ["z"] = z
            };

            this.slot = 23;
            this.extraDataToRemove.Remove("direction");
        }

        public void SetPosition(int x, int y, int z)
        {
            this.position = new JsonObject
            {
                ["x"] = x,
                ["y"] = y,
                ["z"] = z
            };

            this.slot = 23;

            this.extraDataToRemove.Remove("position");
        }

        public void ClearPosition() {
            this.slot = -1;
            this.position = null;
            this.extraDataToRemove.Add("position");
        }

        public void ClearDirection() {
            this.slot = -1;
            this.direction = null;
            this.extraDataToRemove.Add("direction");
        }

        public void AddClearData(string value) {
            this.extraDataToRemove.Add(value);
        }

        public void SetSlot(int slot) => this.slot = slot;
        public int GetSlot() => this.slot;

        public ItemType GetType() {
            return this.type;
        }

        public JsonObject GetMetaData() {
            return this.metadata;
        }

        public void SetMetaData(JsonObject metadata) =>this.metadata = metadata;

        public void AddMetaData(string key, dynamic value) {
            this.metadata[key] = value;
            this.metadataToRemove.Remove(key);
        }

        public void RemoveMetaData(string key) {
            this.metadata.Remove(key);
            this.metadataToRemove.Add(key);
        }

        public void ClearUpdate() {
            this.beenEdited = false;
            this.extraDataToRemove.Clear();
        }

        public void MarkForUpdate() => this.beenEdited = true;

        public void Consume(int? qty) {
            if (this.units == null)
                return;

            if (qty == null)
                return;

            this.units = this.units - qty;
        }

        public int? GetUnits() => this.units;

        public bool HasItemBeenEdited() {
            return this.beenEdited;
        }

        public JsonObject ToJson() {
            JsonObject j = new JsonObject
            {
                ["item_id"] = this.item_id,
                ["guid"] = this.guid,
                ["metadata"] = this.metadata.DeepClone(),
                ["units"] = this.units
            };

            if (this.position != null)
            {
                j.Add("position", this.position.DeepClone());
            }

            if (this.direction != null)
                j.Add("direction", this.direction.DeepClone());

            if (this.slot > -1)
                j.Add("slot", this.slot);

            if (this.extraDataToRemove.Count > 0)
                j.Add("remove", JsonSerializer.SerializeToNode(this.extraDataToRemove)!.AsArray());

            if (this.metadataToRemove.Count > 0)
                j.Add("remove_metadata", JsonSerializer.SerializeToNode(this.metadataToRemove)!.AsArray());

            return j;
        }
    }
}