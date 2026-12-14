using CreCraftStudios.HunterReborn.Gameserver.Game;
using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.HttpRequests.APIServer
{
    public class AddItem
    {
        public static async Task<IResult> Handle(HttpContext ctx, ILogger<AddItem> logger) {
            if (Utils.IsAPIServerTokenNotVerified(ctx))
            {
                logger.LogWarning("AddItem has failed authentication");
                return Results.Unauthorized();
            }

            string sessionHashed = ctx.Request.Headers["x-session"].FirstOrDefault();
            if (sessionHashed == null)
                return Results.BadRequest();

            Session? session = GameManager.Get().GetSession(sessionHashed);
            if (session == null)
                return Results.NotFound();

            try
            {
                var body = await JsonNode.ParseAsync(ctx.Request.Body);
                JsonObject? json = body["item"]?.AsObject();
                //logger.LogDebug($"AddItem Json {ctx.Request.Body}");
                if (json==null)
                    return Results.BadRequest();

                //var json = //JsonObject.Parse(jsonBody).AsObject();

                int item_id;
                string guid;
                if (Utils.IsJsonKeyValueNotValid<int>(json, "item_id", out item_id) ||
                    Utils.IsJsonKeyValueNotValid<string>(json, "guid", out guid))
                    return Results.BadRequest();

                Item item = new Item(Utils.GetItemType(item_id), item_id, guid, json["units"]?.GetValue<int>());
                item.SetMetaData(json["metadata"]!.AsObject().DeepClone().AsObject());
                Profile profile = session.GetProfile();
                profile.GetInventory().AddItem(item);

                JsonObject update = new JsonObject
                {
                    ["items"] = new JsonObject
                    {
                        ["items"] = new JsonArray
                        {
                            json.DeepClone()
                        },
                        ["infos"] = new JsonArray { 
                            GameManager.Get().configs.GetItemInfoFromId(item_id)
                        }
                    },
                    ["update"]=10
                };
                profile.AddUpdate(update);
                return Results.NoContent();
            } catch (Exception err) {
                logger.LogError(err, "AddItem ran into an exception");
                return Results.InternalServerError();
            }

        }

        public static void Register(WebApplication app, ILogger<AddItem> logger) {
            app.MapPost("/api_server/add_item", async (HttpContext ctx) =>
            {
                return await Handle(ctx, logger);
            });
        }
    }
}