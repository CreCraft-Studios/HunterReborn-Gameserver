using CreCraftStudios.HunterReborn.Gameserver.Enums;
using CreCraftStudios.HunterReborn.Gameserver.Game.Animals;
using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using CreCraftStudios.HunterReborn.Gameserver.HttpRequests;
using CreCraftStudios.HunterReborn.Gameserver.Security.Cryptography;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game
{
    public class Session
    {
        public readonly string HASHED_SESSION_TOKEN;
        public readonly string API_SESSION_TOKEN;
        public readonly ReserveId RESERVE;

        private readonly Profile profile;

        private readonly Dictionary<int, Animal?> ANIMALS = new();
        public bool gotHarvestMessage = false;

        public Session(string SESSION_TOKEN, string API_SESSION_TOKEN, ReserveId RESERVE, Profile profile)
        {
            this.HASHED_SESSION_TOKEN = Hash.SHA256(SESSION_TOKEN);
            this.API_SESSION_TOKEN = API_SESSION_TOKEN;
            this.RESERVE = RESERVE;
            this.profile = profile;
        }

        public Profile GetProfile() => this.profile;

        public void AddAnimal(Animal animal)=>this.ANIMALS[animal.individualId] = animal;

        public void RemoveAniaml(Animal animal) => this.ANIMALS.Remove(animal.individualId);
        public Animal? GetAnimal(int id) => this.ANIMALS.GetValueOrDefault(id, null);

        public bool DoesAnimalExist(int id) => this.ANIMALS.ContainsKey(id);

        public void End() {
            this.profile.Dispose();
        }

        public async Task<bool> EndAsync() {
            HTTPSessionRequests request = new(this);
            JsonNode? json = await request.SendPostFormContentAsync("gameserver/session/end", new());
            this.profile.Dispose();
            if (json == null)
                return true;

            return json!["success"]!.GetValue<bool>();
        }
    }
}