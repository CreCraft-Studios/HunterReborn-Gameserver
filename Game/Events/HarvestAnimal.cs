using CreCraftStudios.HunterReborn.Gameserver.Game.Animals;
using CreCraftStudios.HunterReborn.Gameserver.Game.Events.ToClient;
using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using CreCraftStudios.HunterReborn.Gameserver.HttpRequests;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public class HarvestAnimal : Event
    {
        public HarvestAnimal() : base(3){}

        public override async Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates)
        {
            if (json["antlers_score_percentage"] is not JsonValue _score || !_score.TryGetValue<float>(out float _))
            {
                Console.WriteLine("No score percentage");
                return false;
            }

            if (json["antlers_seed"] is not JsonValue _seed || !_seed.TryGetValue<int>(out int _))
            {
                Console.WriteLine("No seed");
                return false;
            }

            if (json["scale"] is not JsonValue _scale || !_scale.TryGetValue<float>(out float _))
            {
                Console.WriteLine("No scale");
                return false;
            }

            if (json["individual"] is not JsonValue _indiv || !_indiv.TryGetValue<int>(out int _))
            {
                Console.WriteLine("No individ");
                return false;
            }

            Session session = GameManager.Get().GetSessionFromProfile(profile);
            if (session == null)
            {
                GameManager.Get().logger.LogWarning($"Game session can't be found for user {profile.HOSTNAME} '{profile.UUID}'");
                return false;
            }

            Animal animal = session.GetAnimal(json["individual"]!.GetValue<int>());
            if (animal == null)
            {
                GameManager.Get().logger.LogWarning($"Animal with individual id {json["individual"]!.GetValue<int>()} can't be found for session (HASHED) '{session.HASHED_SESSION_TOKEN}'");
                return false;
            }

            int seed, harvest_value, integrity, wound_time;
            float score_percentage, scale;
            string texture;

            if (json["antlers_score_percentage"] is not JsonValue _percentage || !_percentage.TryGetValue<float>(out score_percentage)) {
                Console.WriteLine("No antlers_score_percentage provided for HarvestAnimal event");
                return false;
            }

            if (json["antlers_seed"] is not JsonValue _antler || !_antler.TryGetValue<int>(out seed))
            {
                Console.WriteLine("No antlers_seed provided for HarvestAnimal event");
                return false;
            }

            if (json["base_texture"] is not JsonValue _texture || !_texture.TryGetValue<string>(out texture))
            {
                Console.WriteLine("No base_texture provided for HarvestAnimal event");
                return false;
            }

            if (json["harvest_value"] is not JsonValue _value || !_value.TryGetValue<int>(out harvest_value))
            {
                Console.WriteLine("No harvest_value provided for HarvestAnimal event");
                return false;
            }

            if (json["scale"] is not JsonValue _scale_ || !_scale_.TryGetValue<float>(out scale))
            {
                Console.WriteLine("No scale provided for HarvestAnimal event");
                return false;
            }

            if (json["trophy_integrity"] is not JsonValue trophy_integrity || !trophy_integrity.TryGetValue<int>(out integrity))
            {
                Console.WriteLine("No trophy_integrity provided for HarvestAnimal event");
                return false;
            }

            if (json["wound_time"] is not JsonValue _wound_time || !_wound_time.TryGetValue<int>(out wound_time))
            {
                Console.WriteLine("No wound_time provided for HarvestAnimal event");
                return false;
            }

            animal.SetScorePercentage(score_percentage);
            animal.SetAntlerSeed(seed);
            animal.SetBaseTexture(texture);
            animal.SetHarvestValue(harvest_value);
            animal.SetScale(scale);
            animal.SetTrophyIntegrity(integrity);
            animal.SetWoundTime(wound_time);
            animal.GetScoreInfo().GenerateScore();

            HTTPSessionRequests httpRequest = new(session);

            Dictionary<string, string> data = new() {
                {
                    "animal", JsonSerializer.Serialize(animal.ToJson())
                },
                {
                    "score", animal.GetScoreInfo().GetScore().ToString(CultureInfo.InvariantCulture)
                },
                {
                    "type", animal.GetScoreInfo().GetScoreType().Replace("(", "").Replace(")", "")
                },
                {
                    "css", animal.GetScoreInfo().GetCSS().ToString(CultureInfo.InvariantCulture)
                },
                {
                    "disqualified", animal.IsDisqualified().ToString()
                },
                {
                    "animal_id", ((int)animal.GetAnimalId()).ToString()
                }
            };

#if DEBUG
            GameManager.Get().logger.LogDebug($"[HarvestAnimal] Data getting sent: {String.Join(Environment.NewLine, data.Select(x=>$"{x.Key}: {x.Value}"))}");
#endif

            JsonNode? responseJson = await httpRequest.SendPostFormContentAsync("gameserver/session/harvest", data);
            if (responseJson == null)
                return false;

            if (responseJson["success"]!.GetValue<bool>() == false)
                GameManager.Get().logger.LogError($"API Server responded with success false for harvest.\nMessage: {responseJson["reason"]!.GetValue<string>()}\nCode:{responseJson["code"]!.GetValue<int>()}");


            if (responseJson["balance"] is JsonValue _balance && _balance.TryGetValue<int>(out int balance))
                profile.SetGms(balance);

            JsonObject repsonse = new()
            {
                ["individual"] = json["individual"]!.GetValue<int>(),
                ["trophy_shot"] = 1,
                ["update"] = 6,
                ["kill_id"] = responseJson["harvest_id"]!.GetValue<int>(),
                ["score"] = (animal.IsDisqualified() ? 0 : animal.GetScoreInfo().GetScore()),
                ["score_type"] = (animal.IsDisqualified() ? "" : animal.GetScoreInfo().GetScoreType()),
                ["score_text"] = (animal.IsDisqualified() ? "Disqualified" : animal.GetScoreInfo().GetScoreText()),
                ["css"] = (animal.IsDisqualified() ? 0 : animal.GetScoreInfo().GetCSS())
            };
            updates.Add(repsonse);

            if (!session.gotHarvestMessage)
            {
                Message.SendMessage("Your harvest and it's score has been saved and recorded on the server. Trophy shots and past hunt lookups aren't supported yet.", Message.Icons.DOC, updates);
                session.gotHarvestMessage = true;
            }
                session.RemoveAniaml(animal);
            return true;
        }
    }
}