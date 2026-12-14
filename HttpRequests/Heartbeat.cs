using CreCraftStudios.HunterReborn.Gameserver.Game;
using CreCraftStudios.HunterReborn.Gameserver.Game.Events;
using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.HttpRequests
{
    public class Heartbeat
    {
        public static async Task<IResult> Handle(GameManager manager, HttpContext ctx, ILogger<Heartbeat> logger)
        {
            using var reader = new StreamReader(ctx.Request.Body);
            string body = await reader.ReadToEndAsync();
            string sessionToken = ctx.Request.Headers["X-Hun-Session"].FirstOrDefault() ?? null;
            if (sessionToken == null)
                return Utils.ReturnError();

            Session session = manager.GetSessionAddHash(sessionToken);
            if (session == null)
                return Utils.ReturnError();

            Profile profile = session.GetProfile();
            profile.ResetTimeout();

            JsonObject json = JsonNode.Parse(body)?.AsObject();
            if (json == null)
                return Utils.ReturnError();

#if DEBUG
            logger.LogDebug($"Json from client to heartbeat before given to event manager:\n{json.ToString()}");
#endif

            JsonArray updates = new();

            if (json.ContainsKey("events")) {
                if (!(json["events"] is JsonArray))
                    return Utils.ReturnError();

                JsonArray jArray = json["events"]!.AsArray();
                foreach (JsonObject @event in jArray) {
                    if (!@event.ContainsKey("event") || @event["event"] is not JsonValue value || !value.TryGetValue<int>(out int e))
                        return Utils.ReturnError();

                    int event_id = @event["event"]!.GetValue<int>();
                    if (!await EventsManager.HandleEvent(event_id, profile, @event, updates, logger))
                        return Utils.ReturnError();
                }
            }

            if (profile.NeedsToHandleUpdate())
                profile.HandleUpdate(updates);

            JsonObject jsonResponse = new JsonObject
            {
                ["updates"] = updates,
                ["err"] = 0
            };

            string strJsonResponse = jsonResponse.ToJsonString();
#if DEBUG
            logger.LogDebug($"Returned updates response to client:\n{strJsonResponse}");
#endif
            return Results.Content(strJsonResponse, "application/json");
        }

        public static void Register(WebApplication app, ILogger<Heartbeat> logger)
        {
            app.MapPost("/json/rgc-01-00/Hunter_GameClient/heartbeat", async (GameManager manager, HttpContext ctx) =>
            {
                return await Handle(manager, ctx, logger);
            });

            app.MapPost("/v1/json/hunter_gameclient/heartbeat", async (GameManager manager, HttpContext ctx) =>
            {
                return await Handle(manager, ctx, logger);
            });
        }
    }
}
