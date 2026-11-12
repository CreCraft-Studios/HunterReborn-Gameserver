using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public class UploadPhoto : Event
    {
        public UploadPhoto() : base(4)
        {
        }

        public override async Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates)
        {
            JsonObject returnJson = new JsonObject
            {
                ["url"] = "http://127.0.0.1",
                ["photo_type"]=1,
                ["thumb_url"]="http://127.0.0.1",
                ["hash"]=1,
                ["update"]=11
            };

            updates.Add(returnJson);

            return true;
        }
    }
}