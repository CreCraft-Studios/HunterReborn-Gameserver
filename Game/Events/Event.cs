using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public abstract class Event : IEvent
    {
        public readonly int id;

        public Event(int id) {
            this.id = id;
        }

        public abstract Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates);
    }
}