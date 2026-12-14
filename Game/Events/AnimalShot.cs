using CreCraftStudios.HunterReborn.Gameserver.Enums;
using CreCraftStudios.HunterReborn.Gameserver.Game.Animals;
using CreCraftStudios.HunterReborn.Gameserver.Game.Events.ToClient;
using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public class AnimalShot : Event
    {
        public AnimalShot() : base(1){}

        public override async Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates)
        {
            int player_x, player_y, player_z, x, y, z, organ_1, organ_2, animal_state, player_pose, weapon_id, scope_id, ammo_id, distance_cms, individual;

            if (Utils.IsJsonKeyValueNotValid<int>(json, "ammunition_id", out ammo_id) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "animal_state", out animal_state) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "distance_cms", out distance_cms) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "organ1", out organ_1) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "organ2", out organ_2) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "player_x", out player_x) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "player_y", out player_y) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "player_z", out player_z) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "pose", out player_pose) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "scope_id", out scope_id) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "weapon_id", out weapon_id) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "x", out x) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "y", out y) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "z", out z) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "individual", out individual) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "species"))
                return false;

            /*if (json["ammunition_id"] is not JsonValue _ammo_id || !_ammo_id.TryGetValue<int>(out ammo_id)) {
                Console.WriteLine("No ammunition_id provided for AnimalShot event");
                return false;
            }

            if (json["animal_state"] is not JsonValue _animal_state || !_animal_state.TryGetValue<int>(out animal_state))
            {
                Console.WriteLine("No animal_state provided for AnimalShot event");
                return false;
            }

            if (json["distance_cms"] is not JsonValue _distance_cms || !_distance_cms.TryGetValue<int>(out distance_cms))
            {
                Console.WriteLine("No distance_cms provided for AnimalShot event");
                return false;
            }

            if (json["organ1"] is not JsonValue _organ1 || !_organ1.TryGetValue<int>(out organ_1))
            {
                Console.WriteLine("No organ1 provided for AnimalShot event");
                return false;
            }

            if (json["organ2"] is not JsonValue _organ2 || !_organ2.TryGetValue<int>(out organ_2))
            {
                Console.WriteLine("No organ2 provided for AnimalShot event");
                return false;
            }

            if (json["player_x"] is not JsonValue _player_x || !_player_x.TryGetValue<int>(out player_x))
            {
                Console.WriteLine("No player_x provided for AnimalShot event");
                return false;
            }

            if (json["player_y"] is not JsonValue _player_y || !_player_y.TryGetValue<int>(out player_y))
            {
                Console.WriteLine("No player_y provided for AnimalShot event");
                return false;
            }

            if (json["player_z"] is not JsonValue _player_z || !_player_z.TryGetValue<int>(out player_z))
            {
                Console.WriteLine("No player_z provided for AnimalShot event");
                return false;
            }

            if (json["pose"] is not JsonValue _pose || !_pose.TryGetValue<int>(out player_pose))
            {
                Console.WriteLine("No pose provided for AnimalShot event");
                return false;
            }

            if (json["scope_id"] is not JsonValue _scope_id || !_scope_id.TryGetValue<int>(out scope_id))
            {
                Console.WriteLine("No scope_id provided for AnimalShot event");
                return false;
            }

            if (json["weapon_id"] is not JsonValue _weapon_id || !_weapon_id.TryGetValue<int>(out weapon_id))
            {
                Console.WriteLine("No weapon_id provided for AnimalShot event");
                return false;
            }

            if (json["x"] is not JsonValue _x || !_x.TryGetValue<int>(out x))
            {
                Console.WriteLine("No x provided for AnimalShot event");
                return false;
            }

            if (json["y"] is not JsonValue _y || !_y.TryGetValue<int>(out y))
            {
                Console.WriteLine("No y provided for AnimalShot event");
                return false;
            }

            if (json["z"] is not JsonValue _z || !_z.TryGetValue<int>(out z))
            {
                Console.WriteLine("No z provided for AnimalShot event");
                return false;
            }

            if (json["individual"] is not JsonValue _individual || !_individual.TryGetValue<int>(out individual)) {
                Console.WriteLine("No individual provided for AnimalShot event");
                return false;
            }

            if (json["species"] is not JsonValue _species || !_species.TryGetValue<int>(out int _)) {
                Console.WriteLine("No species provided for AnimalShot event");
                return false;
            }*/

            Session session = GameManager.Get().GetSessionFromProfile(profile);
            Animal animal = (session.DoesAnimalExist(individual) ? session.GetAnimal(individual) : new(individual));
            //For some reason on this event the client gives the species id +1 value of it's actual id. So we need to -1 one to give it the correct id
            animal.SetAnimalId((AnimalId)((json["species"]!.GetValue<int>()) - 1));
            ShotInfo shot = new(player_x, player_y, player_z, x, y, z, organ_1, organ_2, animal_state, player_pose, weapon_id, scope_id, ammo_id, distance_cms);
            animal.AddShotInfo(shot);

            //After some test animal state 16 appears to be when running from the jeep
            if (json["animal_state"].GetValue<int>() == 16)
                animal.Disqualifiy();

            //Disqualifiy this animal after getting shot with wrong ammo
            JsonArray ethical = GameManager.Get().configs.GetEthical()[((int)animal.GetAnimalId()).ToString()].AsArray();
            if (!ethical.Any(x => (int?)x == ammo_id) && !animal.IsDisqualified())
            {
                animal.Disqualifiy();

                string[] messages = new string[] {
                    "Oi! Wrong ammo, mate. That animal deserves better than whatever you just shoved down the barrel.",
                    "Listen here, champ. We talked about using the RIGHT ammo for the RIGHT animal. What part of that was confusing?",
                    "Oi! What do you think you're doing using that ammo on this animal? Use the right ammunition next time!"
                };
                Random rand = new();
                Message.SendMessage(messages[rand.Next(0,3)], Message.Icons.DOC, updates);
            }

            return true;
        }
    }
}