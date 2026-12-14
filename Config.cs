using CreCraftStudios.HunterReborn.Gameserver.Enums;
using CreCraftStudios.HunterReborn.Gameserver.Game;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver
{
    public class Config
    {
        private readonly Dictionary<ReserveId, JsonObject> SPAWNS = new();
        private readonly Dictionary<string, JsonObject> LOCALS = new();
        private readonly Dictionary<string, JsonObject> LOCATION_LOCALS = new();

        private readonly Dictionary<int, JsonObject> ITEM_INFOS = new();

        private JsonObject json;

        private readonly JsonObject ethical;

        public Config() {
            try
            {
                this.LoadReserves();
                this.LoadLocals();
                this.LoadLocationLocals();
                this.LoadItemInfos(this.LoadJson("Configs/item_infos.json"));

                JsonObject config = this.LoadJson("Configs/config.json");
                JsonObject senses = this.LoadJson("Configs/Animals/senses.json");
                JsonObject ethical_list = this.LoadJson("Configs/Animals/ethical_list.json");
                JsonObject species = this.LoadJson("Configs/Animals/species.json");
                JsonObject locs = this.LoadJson("Configs/Locations/locations.json");
                JsonObject dog_skills = this.LoadJson("Configs/Skills/dog_skills.json");
                JsonObject localization = this.LoadJson("Configs/localization.json");
                JsonObject collectables = this.LoadJson("Configs/collectables.json");
                JsonObject stats = this.LoadJson("Configs/user_stats.json");
                JsonObject achievements = this.LoadJson("Configs/achievements.json");

                this.ethical = this.LoadJson("Configs/Animals/ethical.json");

                JsonObject shop = new JsonObject {
                    ["ingame_store"] = new JsonArray() {
                        new JsonObject {
                            ["id"] = 744,//Taxidermy 
                            ["silver_price"] = 100
                        },
                        new JsonObject {
                            ["id"]=1111,//Skull Mount
                            ["silver_price"]=100
                        }
                    }
                };
                JsonObject boost = new JsonObject {
                    ["boost"] = this.LoadJson("Configs/boost.json")
                };
                

                this.json = this.MergeJsonObjects(config, ethical_list, senses, species, locs, dog_skills, shop, boost, localization, collectables, stats, achievements);
            }
            catch (IOException err) { 
                GameManager.Get().logger.LogError(err, "Error with loading configs.");
            }
        }

        private void LoadItemInfos(JsonObject json) {
            JsonArray infos = json["infos"]!.AsArray();

            foreach (JsonObject obj in infos) {
                this.ITEM_INFOS.Add(obj!["item_id"]!.GetValue<int>(), obj);
            }
        }

        public JsonObject GetItemInfoFromId(int id) { 
            return this.ITEM_INFOS[id].DeepClone()!.AsObject();
        }

        public JsonObject GetJsonConfig() {
            return this.json.DeepClone()!.AsObject();
        }

        public JsonObject GetEthical() {
            return this.ethical;
        }

        private JsonObject LoadJson(string file) { 
            string content = File.ReadAllText(file);
            JsonObject json = JsonNode.Parse(content)!.AsObject();
            return json;
        }

        private JsonObject MergeJsonObjects(params JsonObject[] objs) {
            JsonObject main = new JsonObject();

            foreach (var @object in objs)
            {
                foreach (var prop in @object)
                {
                    main[prop.Key] = prop.Value?.DeepClone();
                }
            }

            return main;
        }

        private void LoadLocationLocals()
        {
            string[] files = Directory.GetFiles("Configs/Locations/Descri");
            foreach (string file in files) {
                this.LOCATION_LOCALS.Add(Path.GetFileNameWithoutExtension(file), this.LoadJson(file));
            }
        }

        private void LoadLocals()
        {
            string[] files = Directory.GetFiles("Configs/Local");
            foreach (string file in files) { 
                this.LOCALS.Add(Path.GetFileNameWithoutExtension(file), this.LoadJson(file));
            }
        }

        private void LoadReserves()
        {
            string[] reserves = [
                "whitehart_island.json",
                "loggers_point.json",
                "settler_creeks.json",
                "redfeather_falls.json",
                "hirschfelden.json",
                "hemmeldal.json",
                "rougarou_bayou.json",
                "valdesbois.json",
                "bushrangers_run.json",
                "whiterime_ridge.json",
                "timbergold_trails.json",
                "piccabeen_bay.json"];

            for (int i = 0; i < reserves.Length; i++) {
                string path = Path.Combine("Configs/Reserves/Spawns", reserves[i]);
                this.SPAWNS.Add((Enum.GetValues<ReserveId>()[i]), this.LoadJson(path));
            }
        }

        public JsonObject GetReserveSpawn(ReserveId id) {
            return this.SPAWNS[id];
        }

        public JsonObject GetLocal(string id) { 
            return this.LOCALS[id];
        }

        public JsonObject GetLocationLocal(string id) { 
            return this.LOCATION_LOCALS[id];
        }
    }
}