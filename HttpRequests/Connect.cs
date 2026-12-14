using CreCraftStudios.HunterReborn.Gameserver.Enums;
using CreCraftStudios.HunterReborn.Gameserver.Game;
using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using Microsoft.Extensions.WebEncoders.Testing;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.HttpRequests
{
    public class Connect
    {
        public static async Task<IResult> Handle(GameManager manager, HTTPRequests http, HttpContext ctx, ILogger<Connect> logger) {
            string? huntSessionToken = ctx.Request.Headers["X-Hun-Session"].FirstOrDefault("");
            if (String.IsNullOrEmpty(huntSessionToken))
                return Results.BadRequest();

            Dictionary<string, string> form = new()
            {
                ["session"] = huntSessionToken
            };

            Profile.Builder builderProfile = Profile.Create();

            JsonNode? APISessionJson = await http.SendPostFormContentAsync("gameserver/session/connect", form);

            ctx.Response.Headers.Append("Connection", "keep-alive");
            ctx.Response.Headers.Append("Cache-Control", "no-cache");
            ctx.Response.Headers.Append("access-control-allow-origin", "*");

            JsonArray species_ammo = new JsonArray();

            JsonObject config = manager.configs.GetJsonConfig();

#if DEBUG
            logger.LogDebug($"JSON from API server with connect:\n{APISessionJson.ToString()}");
#endif

            try
            {
                SetExpedition(config, APISessionJson!["game_session"]!.AsObject());
                SetWallet(config, APISessionJson["profiles"]!.AsObject());
                SetBoostConfig(config, APISessionJson["inventory"]!.AsObject());
                SetAccountInfo(config, APISessionJson!.AsObject(), builderProfile);
                SetSpawnLicenseInfo(config, APISessionJson["licenses"]!.AsObject());

#if DEBUG
                logger.LogDebug($"JSON data that API server responded with: \n{APISessionJson["inventory"]}");
#endif

                ReserveId reserveId = (ReserveId)APISessionJson["game_session"]!["reserve"]!.GetValue<int>();
                SetInventory(config, APISessionJson["inventory"]!.AsObject(), manager, builderProfile, reserveId);
                SetSkills(config, APISessionJson["levels"]!.AsObject());

                JsonObject spawns = manager.configs.GetReserveSpawn(reserveId);

                config.Add("err", 0);
                config.Add("populations", spawns!["populations"]!.DeepClone());
                /*config.Add("spawn", new JsonArray {
                    new JsonObject {
                        ["population_id"] = 164,
                        ["group"] = new JsonArray {
                            new JsonObject{ ["active"]=0},
                            new JsonObject {
                                          ["min_feature"]= -1,
                                          ["max_feature"]= -1,
                                          ["male_count"]= 5,
                                          ["wounded_state"]= 0,
                                          ["active"]= 1,
                                          ["radius"]= 0,
                                          ["female_count"]= 5,
                                          ["interest_x"]= -10384,
                                          ["interest_z"]= 7918,
                                          ["texture_id"]= -1,
                                          ["min_weight"]= 4,
                                          ["interest_time"]= 21600,
                                          ["max_weight"]= 100,
                                          ["x"]= -10384,
                                          ["z"]= 7918
                            }
                        },
                        ["species"]=43,
                        ["spawn_map_id"]=7
                    }
                });*/
                //config.Add("competitions", new JsonArray());
                config.Add("shot_evidence", 0);
                config.Add("items_locale", manager.configs.GetLocal(APISessionJson["profiles"]!["local"]!.GetValue<string>())["items_locale"]!.AsArray().DeepClone());
                //config.Add("ingame_event", null);
                config.Add("locations_descr", manager.configs.GetLocationLocal(APISessionJson["profiles"]!["local"]!.GetValue<string>())["locations_descr"]!.AsArray().DeepClone());

                JsonArray? populations = spawns["populations"]!.AsArray();
                foreach (JsonObject obj in populations)
                {
                    AnimalId animal = AnimalId.NONE;
                    if (!Enum.TryParse<AnimalId>(obj!["animal"]!.GetValue<string>(), true, out animal) || !Enum.IsDefined(animal))
                        continue;

                    JsonObject ammo = new JsonObject
                    {
                        ["species_id"] = ((int)animal).ToString(),
                        ["ammo"] = manager.configs.GetEthical()[((int)animal).ToString()].DeepClone()
                    };
                    species_ammo.Add(ammo);
                }
                config.Add("species_ammo", species_ammo);

                var options = new JsonSerializerOptions { Encoder = JavaScriptTestEncoder.UnsafeRelaxedJsonEscaping };
                var finalJson = JsonSerializer.Serialize(config, options);

                Profile profile = builderProfile.Build();
                Session session = new(huntSessionToken, APISessionJson["server"]!["token"]!.GetValue<string>(), reserveId, profile);

                manager.RegisterSession(session);

#if DEBUG
                manager.logger.LogDebug($"[Connect] JSON Connect response:\n\n{finalJson}");
#endif

                return Results.Content(finalJson, "application/json");
            }
            catch (Exception err) {
                logger.LogCritical(err, "Exception has happend when handling connect request");
                return Results.Content("{err:1}", "application/json");
            }
        }

        private static void SetSkills(JsonObject config, JsonObject APIResponse) {
            config.Add("skills", new JsonObject
            {
                ["weapon"] = APIResponse["shooting"]!.AsObject().DeepClone(),
                ["tracking"] = APIResponse["tracking"]!.AsArray().DeepClone(),
                ["spotting"]= APIResponse["spotting"]!.AsArray().DeepClone()
            });
        }

        private static void SetExpedition(JsonObject config, JsonObject APIResponse) { 
            config.Add("expedition", new JsonObject {
                ["tutorial_data"] = new JsonArray(),
                ["dir_y"] = APIResponse["dir_y"]!.GetValue<int>(),
                ["dir_x"] = APIResponse["dir_x"]!.GetValue<int>(),
                ["dir_z"]= APIResponse["dir_z"]!.GetValue<int>(),
                ["start_time"]= APIResponse["start_time"]!.GetValue<int>(),
                ["lodge"]= APIResponse["lodge"]!.GetValue<int>(),
                ["weather"]=4,
                ["disruptive"]=0,
                ["tutorial"]=-1,
                ["expedition_id"]= APIResponse["id"]!.GetValue<int>(),
                ["mode"]=0,
                ["y"]= APIResponse["y"]!.GetValue<int>(),
                ["x"]= APIResponse["x"]!.GetValue<int>(),
                ["z"]= APIResponse["z"]!.GetValue<int>(),
                ["end_time"]=0
            });
        }

        private static void SetWallet(JsonObject config, JsonObject APIResponse) {
            config.Add("wallet", new JsonObject
            {
                ["em"] = 0,
                ["gm"] = APIResponse["gms"]!.GetValue<int>()
            });
        }

        private static void SetBoostConfig(JsonObject config, JsonObject APIResponse) {
            foreach (var item in config["boost"]!.AsObject()["boost"]!.AsArray())
            {
                switch (item!["item"]!["id"]!.GetValue<int>()) {
                    case 92:
                        item["own"] = APIResponse["own_upgrade_capacity"]!.GetValue<bool>();
                        break;
                    case 178:
                        item["own"] = APIResponse["own_small_item_pouch_01"]!.GetValue<bool>();
                        break;
                    case 179:
                        item["own"] = APIResponse["own_small_item_pouch_02"]!.GetValue<bool>();
                        break;
                    case 180:
                        item["own"] = APIResponse["own_small_item_pouch_03"]!.GetValue<bool>();
                        break;
                    case 181:
                        item["own"] = APIResponse["own_small_weapon_holster_01"]!.GetValue<bool>();
                        break;
                    case 782:
                        item["own"] = APIResponse["own_waterfowl_caller_necklace"]!.GetValue<bool>();
                        break;
                    case 674:
                        item["own"] = APIResponse["own_dog_gps_collar_01"]!.GetValue<bool>();
                        break;
                }
            }
        }

        private static void SetAccountInfo(JsonObject config, JsonObject APIResponse, Profile.Builder builder) {
            config.Add("account_info", new JsonObject
            {
                ["locale"] = APIResponse["profiles"]!["local"]!.GetValue<string>(),
                ["facebook_id"] = null,
                ["has_password"] = 1,
                ["share_on_facebook"] = 0,
                ["timezone"] = "",
                ["id"] = APIResponse["profiles"]!["user_id"]!.GetValue<int>(),
                ["user_id"] = APIResponse["profiles"]!["user_id"]!.GetValue<int>(),
                ["uuid"] = APIResponse["profiles"]!["uuid"]!.GetValue<string>(),
                ["country"] = "",
                ["account_state"] = 0,
                ["steam_id"] = "",
                ["user_group"] = 1,
                ["email_verified"] = 1,
                ["email"] = ""
            });

            config.Add("network", new JsonObject
            {
                ["handle"] = APIResponse["profiles"]!["display_name"]!.GetValue<string>(),
                ["singleplayer"] = APIResponse["game_session"]!["singleplayer"]!.GetValue<bool>(),
                ["ip"] = "127.0.0.1",
                ["clients"] = null,
                ["host"] = APIResponse["profiles"]!["user_id"]!.GetValue<int>(),
                ["user_id"] = APIResponse["profiles"]!["user_id"]!.GetValue<int>(),
                ["max_players"] = APIResponse["game_session"]!["max_players"]!.GetValue<int>()
            });

            config.Add("account", new JsonObject {
                ["handle"]= APIResponse["profiles"]!["display_name"]!.GetValue<string>(),
                ["account_id"] = APIResponse["profiles"]!["user_id"]!.GetValue<int>(),
                ["gender"] = APIResponse["profiles"]!["gender"]!.GetValue<int>(),
                ["hostname"] = APIResponse["profiles"]!["hostname"]!.GetValue<string>(),
                ["facebook_enabled"] = false,
                ["face"] = APIResponse["profiles"]!["avatar"]!.GetValue<int>(),
                ["membership"] = 0,
                ["avatar_url"] = "",
                ["avatar"] = APIResponse["profiles"]!["avatar"]!.GetValue<int>(),
                ["share_on_facebook"] = false,
                ["user_id"] = APIResponse["profiles"]!["user_id"]!.GetValue<int>(),
                ["fullbody_avatar"] = APIResponse["profiles"]!["avatar_body"]!.GetValue<int>(),
                ["avatar_id"] = APIResponse["profiles"]!["avatar"]!.GetValue<int>(),
                ["hunterscore"] = APIResponse["profiles"]!["hunterscore"]!.GetValue<int>(),
            });

            builder.SetUser_ID(APIResponse["profiles"]!["user_id"]!.GetValue<int>())
                .SetUUID(APIResponse["profiles"]!["uuid"]!.GetValue<string>())
                .SetUsername(APIResponse["profiles"]!["display_name"]!.GetValue<string>())
                .SetHostname(APIResponse["profiles"]!["hostname"]!.GetValue<string>());
        }

        private static void SetSpawnLicenseInfo(JsonObject config, JsonObject APIResponse) {
            //Remove this to enable license system
            config.Add("spawn_licenses", new JsonArray(
                Enumerable.Range(0, 59)
                .Select(_ => (JsonNode?)JsonValue.Create(1))
                .ToArray()
                ));
            return;

            int[] licenses = new int[59];
            foreach (var item in APIResponse) {
                AnimalId animal = AnimalId.NONE;
                if (!Enum.TryParse<AnimalId>(item.Key, true, out animal) || !Enum.IsDefined(animal)) {
                    Console.WriteLine($"Unknown animal id {item.Key}");
                    continue;
                }

                /*if (Animals.IsNonTypical(animal))
                    animal = Animals.ConvertNonTypicalToTypical(animal);*/

                int idx = Animals.GetAnimalIdIndex(animal);
                Console.WriteLine($"Animal {animal} ID {(int)animal} index: {idx}");

                long time = item.Value!.GetValue<long>();

                if (time == -1) {
                    licenses[idx] = 1;
                    continue;
                }

                if (Utils.TimeExpired(time))
                    licenses[idx] = 0;
                else
                    licenses[idx] = 1;
            }

            JsonArray lic = new JsonArray();

            foreach (int lic2 in licenses)
            {
                lic.Add(lic2);
            }

            config.Add("spawn_licenses", lic);
        }

        private static void SetInventory(JsonObject config, JsonObject APIResponse, GameManager manager, Profile.Builder builderProfile, ReserveId reserveId) {
            JsonArray items = new JsonArray();

            foreach (var item in APIResponse["items"]!.AsObject())
            {
                items.Add(item.Value!.DeepClone());
            }

            JsonObject inven = new JsonObject {
                ["items"] = items,
                ["infos"] = SetupItemInfo(items, manager),
                ["active_services"] = new JsonObject {
                    ["STREAK_PROTECTION"] = (Utils.TimeExpired(APIResponse["streak_protection"]!.GetValue<long>())) ? 0 : 1,
                    ["UNLIMITED_FUEL"]= (Utils.TimeExpired(APIResponse["unlimited_fuel"]!.GetValue<long>())) ? 0 : 1,
                    ["UNLIMITED_AMMO"]= (Utils.TimeExpired(APIResponse["unlimited_ammo"]!.GetValue<long>())) ? 0 : 1
                }
            };

            config.Add("inventory", inven);
            builderProfile.SetInventory(Inventory.Create(items));
        }

        private static JsonArray SetupItemInfo(JsonArray inventory, GameManager manager)
        {
            JsonArray json = new JsonArray();

            foreach (JsonObject obj in inventory) {
                int id = obj!["item_id"]!.GetValue<int>();
                json.Add(manager.configs.GetItemInfoFromId(id));
            }

            return json;
        }

        public static void Register(WebApplication app, ILogger<Connect> logger) {
            app.MapPost("/json/rgc-01-00/Hunter_GameClient/connect", async (GameManager manager, HTTPRequests http, HttpContext ctx) =>
            {
                return await Handle(manager, http, ctx, logger);
            });

            app.MapPost("/v1/json/hunter_gameclient/connect", async (GameManager manager, HTTPRequests http, HttpContext ctx) =>
            {
                return await Handle(manager, http, ctx, logger);
            });
        }
    }
}