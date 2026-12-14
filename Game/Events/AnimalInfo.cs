using CreCraftStudios.HunterReborn.Gameserver.Enums;
using CreCraftStudios.HunterReborn.Gameserver.Game.Animals;
using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public class AnimalInfo : Event
    {
        public AnimalInfo() : base(7)
        {
        }

        public override async Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates)
        {
            Session session = GameManager.Get().GetSessionFromProfile(profile);
            if (session == null)
                return false;

            /*if (json["gender"] is not JsonValue _gender || !_gender.TryGetValue<int>(out int _))
                return false;

            if (json["weight_grams"] is not JsonValue _weight || !_weight.TryGetValue<int>(out int _))
                return false;

            if (json["species"] is not JsonValue _species || !_species.TryGetValue<int>(out int _))
                return false;

            if (json["individual"] is not JsonValue _indiv || !_indiv.TryGetValue<int>(out int _))
                return false;*/
            int indiv, weight, gender;
            if (Utils.IsJsonKeyValueNotValid<int>(json, "gender", out gender) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "weight_grams", out weight) ||
                Utils.IsJsonKeyValueNotValid<int>(json, "species") ||
                Utils.IsJsonKeyValueNotValid<int>(json, "individual", out indiv))
                return false;

            //int indiv = json["individual"]!.GetValue<int>();
            

            if (!session.DoesAnimalExist(indiv) || session.GetAnimal(indiv).GetAnimalId() == AnimalId.NONE) {
                Animal animal = (session.DoesAnimalExist(indiv) && session.GetAnimal(indiv).GetAnimalId() == AnimalId.NONE) ? session.GetAnimal(indiv) : new(indiv);

                if (gender == 1)
                    animal.SetFemale();

                animal.SetWeight(weight);
                animal.SetAnimalId((AnimalId)json["species"]!.GetValue<int>());
                session.AddAnimal(animal);

                return true;
            }

            return false;
        }
    }
}
