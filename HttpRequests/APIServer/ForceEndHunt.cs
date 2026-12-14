using CreCraftStudios.HunterReborn.Gameserver.Game;
using CreCraftStudios.HunterReborn.Gameserver.Security.Cryptography;
using System.Security.Cryptography;

namespace CreCraftStudios.HunterReborn.Gameserver.HttpRequests.APIServer
{
    public class ForceEndHunt
    {
        public static async Task<IResult> Handle(HttpContext ctx, ILogger<ForceEndHunt> logger) {
            /*string token = ctx.Request.Headers["Authorization"].FirstOrDefault();
            if (token == null)
            {
                logger.LogCritical("Post request attempt to protected api endpoint. ForceEndHunt, no Authorization header found");
                return Results.Unauthorized();
            }

            if (!token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                logger.LogCritical("Post request attempt to protected api endpoint. ForceEndHunt, Authorization found but doesn't start with Bearer");
                return Results.Unauthorized();
            }

            token = token.Substring(7).Trim();
            if (string.IsNullOrWhiteSpace(token)) {
                logger.LogCritical("ForceEndHunt: Empty Bearer token.");
                return Results.Unauthorized();
            }

            string? storedHashedToken = AppConfig.config.GetValue<string>("Requests:hash");
            if (storedHashedToken == null) {
                logger.LogError("Server doesn't have Requests:hash configured");
                return Results.InternalServerError();
            }

            string tokenHashed = Hash.SHA256(token);

            byte[] storedHashBytes;
            byte[] providedHashBytes;

            try
            {
                storedHashBytes = Convert.FromHexString(storedHashedToken);
                providedHashBytes = Convert.FromHexString(tokenHashed);

                if (storedHashBytes.Length != 32 || providedHashBytes.Length != 32) {
                    logger.LogCritical("ForceEndHunt: Invalid SHA256 hash length.");
                    return Results.InternalServerError();
                }
            }
            catch (FormatException err) {
                logger.LogCritical(err, "ForceEndHunt: invalid authentication hash configuration or format.");
                return Results.InternalServerError();
            }

            if (!CryptographicOperations.FixedTimeEquals(storedHashBytes, providedHashBytes))
            {
                logger.LogCritical("Post request attempt to protected api endpoint. ForceEndHunt, passed other checks but had incorrect token value.");
                return Results.Unauthorized();
            }*/

            if (Utils.IsAPIServerTokenNotVerified(ctx)) {
                logger.LogWarning("ForceEndHunt has failed authentication");
                return Results.Unauthorized();
            }

            string profileUUID = ctx.Request.Headers["x-profile-uuid"].FirstOrDefault();
            if (profileUUID == null)
            {
                logger.LogWarning("ForceEndHunt: header x-profile-uuid is missing or can't find the player profile.");
                return Results.BadRequest();
            }

            Session? session = GameManager.Get().GetSessionFromProfile(profileUUID);
            if (session == null)
            {
                logger.LogWarning("ForceEndHunt: can't find current session");
                return Results.NotFound();
            }

            Console.WriteLine("Attempting to force end hunt");
            GameManager.Get().End(session);

            return Results.NoContent();
        }

        public static void Register(WebApplication app, ILogger<ForceEndHunt> logger) {
            app.MapPost("/api_server/force_end_hunt", async (HttpContext ctx) =>
            {
                return await Handle(ctx, logger);
            });
        }
    }
}
