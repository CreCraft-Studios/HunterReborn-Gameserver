using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public interface IEvent
    {
        public Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates);
    }
}
