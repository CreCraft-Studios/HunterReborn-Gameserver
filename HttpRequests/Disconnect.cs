using CreCraftStudios.HunterReborn.Gameserver.Game;

namespace CreCraftStudios.HunterReborn.Gameserver.HttpRequests
{
    public class Disconnect
    {
        public static async Task<IResult> Handle(GameManager manager, HttpContext ctx) {
            Console.WriteLine("Got request to end hunt");
            string sessionToken = ctx.Request.Headers["X-Hun-Session"].FirstOrDefault() ?? null;
            if (sessionToken == null)
            {
                Console.WriteLine("session token not found");
                return Utils.ReturnError();
            }

            Session? session = GameManager.Get().GetSession(sessionToken);
            if (session == null)
            {
                Console.WriteLine("Session not found");
                return Utils.ReturnError();
            }

            bool success = await GameManager.Get().EndAsync(session);
            if (!success)
            {
                Console.WriteLine("Deletion wasn't successful");
                return Utils.ReturnError();
            }

            return Results.Content("{\"err\":0}", "application/json");
        }

        public static void Register(WebApplication app)
        {
            app.MapPost("/json/rgc-01-00/Hunter_GameClient/disconnect", async (GameManager manager, HttpContext ctx) =>
            {
                return await Handle(manager, ctx);
            });

            app.MapPost("/v1/json/hunter_gameclient/disconnect", async (GameManager manager, HttpContext ctx) =>
            {
                return await Handle(manager, ctx);
            });
        }
    }
}