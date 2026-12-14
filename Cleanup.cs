using CreCraftStudios.HunterReborn.Gameserver.HttpRequests;
using Microsoft.IdentityModel.Tokens;

namespace CreCraftStudios.HunterReborn.Gameserver
{
    public class Cleanup : BackgroundService
    {
        private readonly ILogger<Cleanup> logger;
        private readonly HTTPRequests httpClient;

        public Cleanup(HTTPRequests httpRequests, ILogger<Cleanup> logger)
        {
            this.logger = logger;
            this.httpClient = httpRequests;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromHours(6));

            while (!stoppingToken.IsCancellationRequested) {
                try
                {
                    await timer.WaitForNextTickAsync(stoppingToken);

                    await this.httpClient.SendPostFormContentAsync("gameserver/cleanup", new Dictionary<string, string>());
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception err) {
                    this.logger.LogError(err, "Expcetion when running cleanup job");
                }
            }
        }
    }
}