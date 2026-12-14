
using CreCraftStudios.HunterReborn.Gameserver.Game;
using CreCraftStudios.HunterReborn.Gameserver.Game.Events;
using CreCraftStudios.HunterReborn.Gameserver.HttpRequests;
using CreCraftStudios.HunterReborn.Gameserver.HttpRequests.APIServer;
using Serilog;

namespace CreCraftStudios.HunterReborn.Gameserver
{
    public class Program
    {
        public static void Main(string[] args)
        {
            EventsManager.RegisterEvents();

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddSingleton<GameManager>();
            builder.Services.AddSingleton<HTTPRequests>();
            builder.Services.AddHostedService<Cleanup>();
            AppConfig.config = builder.Configuration;


            builder.Host.UseSerilog((ctx, services, config) =>
            {
                config.MinimumLevel.Debug()
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File(
                    "logs/hunter-reborn-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 20
                    );
            });


            var app = builder.Build();

            _ = app.Services.GetRequiredService<GameManager>();

            app.UseDeveloperExceptionPage();

            Register(app);

            app.MapGet("/game/user/loadout", (HttpContext ctx) =>
            {
                return Results.Content("[]", "application/vnd.game_data.user.loadout+json; type=collection");
            });

            app.Use(async (ctx, next) =>
            {
                ctx.Response.OnStarting(() =>
                {
                    ctx.Response.Headers["cache-control"] = "no-cache";
                    ctx.Response.Headers["Server"] = "HunterReborn";

                    return Task.CompletedTask;
                });

                await next();
            });

            app.Run();
        }

        private static void Register(WebApplication app) {
            var CLogger = app.Services.GetRequiredService<ILogger<Connect>>();
            Connect.Register(app, CLogger);
            Disconnect.Register(app);

            var HBLogger = app.Services.GetRequiredService<ILogger<Heartbeat>>();
            Heartbeat.Register(app, HBLogger);

            var FEHLogger = app.Services.GetRequiredService<ILogger<ForceEndHunt>>();
            ForceEndHunt.Register(app, FEHLogger);

            var AILogger = app.Services.GetRequiredService<ILogger<AddItem>>();
            AddItem.Register(app, AILogger);
        }
    }
}