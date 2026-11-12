using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events.ToClient
{
    public class Message
    {
        public static class Icons {
            public readonly static string DOC = "doc_64.jpg";
        }

        public static void SendMessage(string message, string icon, JsonArray updates) {
            SendMessage(message, icon, 4294967040, updates);
        }

        public static void SendMessage(string message, string icon, uint colour, JsonArray updates) {
            updates.Add(new JsonObject()
            {
                ["text"]=message,
                ["colour"]= colour,
                ["destination"] = "http://127.0.0.1",//$"{AppConfig.config["config:avatar"]}{icon}",
                ["update"]=3,
                ["timer"]=-1,
                ["type"]=100
            });
        }
    }
}