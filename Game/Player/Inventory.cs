using CreCraftStudios.HunterReborn.Gameserver.HttpRequests;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Player
{
    public class Inventory
    {
        private readonly Dictionary<string, Item> ITEMS = new();
        private bool needToUpdate = false;

        /// <summary>
        /// Adds the item to the players inventory. Returns boolean value if it was successful or not. False indicates duplicate GUID.
        /// Server should then respond with err=1 to client
        /// </summary>
        /// <returns>true if was successful. False for duplicate guid</returns>
        public bool AddItem(Item item) {
            if (this.ITEMS.ContainsKey(item.guid))
                return false;


            this.ITEMS[item.guid] = item;
            return true;
        }

        public Item GetItem(string guid) { 
            return this.ITEMS[guid];
        }

        private readonly object updateLock = new();

        public Task<bool> QueueUpdate(Session session) {
            Console.WriteLine("Update queued");
            lock (updateLock) {
                if (this.needToUpdate)
                    return Task.FromResult(true);

                this.needToUpdate = true;
            }

            _ = this.ProcessQueueUpdate(session);
            return Task.FromResult(true);
        }

        private async Task<bool> ProcessQueueUpdate(Session session) {
            Console.WriteLine("Processing update");
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(AppConfig.config.GetValue<int>("send_update_delay")));
                JsonObject requestData = new JsonObject();

                foreach (Item item in this.ITEMS.Values)
                {
                    if (item.HasItemBeenEdited())
                    {
                        requestData.Add(item.guid, item.ToJson());

                        if (item.GetSlot() == 23)
                        {
                            Console.WriteLine($"Item {item.guid} json to be sent:\n{item.ToJson()}");
                        }
                    }
                }

                if (requestData.Count == 0)
                    return true;

                Console.WriteLine("Sending update");
                HTTPSessionRequests request = new HTTPSessionRequests(session);
                JsonNode? response = await request.SendPostFormContentAsync("gameserver/session/update_inventory", new() { { "inventory", requestData.ToString() } });
                if (response == null)
                    return false;

                if (response["success"]!.GetValue<bool>() == false)
                    GameManager.Get().logger.LogError($"API Server responded with success false for update_inventory.\nMessage: {response["reason"].GetValue<string>()}\nCode: {response["code"].GetValue<int>()}");
                else
                {
                    foreach (var item in requestData)
                        this.ITEMS[item.Key].ClearUpdate();
                }

                this.needToUpdate = false;
                return response["success"]!.GetValue<bool>();
            }
            catch (Exception err)
            {
                GameManager.Get().logger.LogError(err, "[Inventory] ProcessQueueUpdate ran into an exception");
                return false;
            }
            finally {
                bool needsAnotherUpdate;

                lock (updateLock) {
                    this.needToUpdate = false;

                    needsAnotherUpdate = this.ITEMS.Values.Any(item => item.HasItemBeenEdited());

                    if (needsAnotherUpdate)
                        this.needToUpdate = true;
                }

                if (needsAnotherUpdate)
                    _ = this.ProcessQueueUpdate(session);
            }
        }

        public static Inventory Create(JsonArray json) {
            Inventory inventory = new Inventory();

            foreach (JsonObject obj in json) {
                
                if (!obj.ContainsKey("item_id") || !obj.ContainsKey("guid"))
                    throw new JsonException("Inventory doesn't contain item_id or guid");

                int item_id = obj["item_id"]!.GetValue<int>();
                string guid = obj["guid"]!.GetValue<string>();

                Item item = new Item(Utils.GetItemType(item_id), item_id, guid, obj["units"]?.GetValue<int>());
                item.SetMetaData(obj["metadata"]!.AsObject().DeepClone().AsObject());

                inventory.AddItem(item);
            }

            return inventory;
        }
    }
}