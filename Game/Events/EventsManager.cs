using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public class EventsManager
    {
        private static Dictionary<int, Event> EVENTS = new();

        private static void Register(Event @event) {
            EVENTS.Add(@event.id, @event);
        }

        //101 - player's location
        //8 - Setting items slot number, Looks to be for when placing and removing placeables. When placed goes to slot 23, slot 17 for large equipment when picked up
        //11 - spotting an animal along with player's location
        //21 - firing weapon with details of distance, ammo id, weapon id, scope id, player's location and pose
        //24 harvest mushroom or collectable
        //25 - Place item down at location
        //36 - Collect antler
        public static void RegisterEvents() {
            Register(new AnimalShot());//1
            Register(new HarvestAnimal());//3
            Register(new UploadPhoto());//4
            Register(new ConsumeItem());//6
            Register(new AnimalInfo());//7
            Register(new SetItemSlot());//8
            Register(new AnimalScoreInfo());//22
            Register(new EditItemMetaData());//23
            Register(new PlaceItem());//25
        }

        public static async Task<bool> HandleEvent(int event_id, Profile profile, JsonObject json, JsonArray updates, ILogger logger) {
            try
            {
                if (EVENTS.ContainsKey(event_id))
                {
#if DEBUG
                    logger.LogDebug($"Event id: {event_id} has json data:\n{json}");
#endif
                    bool h = await EVENTS[event_id].Handle(profile, json, updates);
                    if (!h)
                    {
                        logger.LogError($"Event {event_id} failed");
                    }
                    else logger.LogDebug($"Event {event_id} handled successfully");
                    return h;
                }
                else
                {
                    if (event_id != 101 && event_id != 11 && event_id != 21)
                        logger.LogDebug($"Event id {event_id} doesn't have a handler. Data sent: \n\n{json}");
                }

                return true;
            }
            catch (Exception err) {
                logger.LogCritical(err, "Exception occurred inside EventsManager.HandleEvent");
                return false;
            }
        }
    }
}