using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.HttpRequests
{
    public class HTTPRequests
    {
        protected readonly HttpClient client;

        private readonly ILogger<HTTPRequests> logger;

        public HTTPRequests(ILogger<HTTPRequests> logger) {
            this.client = new();
            this.client.DefaultRequestHeaders.Add("Authorization", $"Bearer {AppConfig.config["Requests:key"]}");
            this.client.DefaultRequestHeaders.Add("X-HunterReborn-GS-V", "0.1.0");
            this.client.DefaultRequestHeaders.UserAgent.ParseAdd(AppConfig.config["Requests:agent"]);

            this.logger = logger;
        }

        public virtual async Task<JsonNode?> SendPostFormContentAsync(string path, Dictionary<string, string> data) {
            try
            {
                HttpResponseMessage response = await client.PostAsync($"{AppConfig.config["Requests:backend_url"]}{path}", new FormUrlEncodedContent(data));
                response.EnsureSuccessStatusCode();

                if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                    return new JsonObject();

                string stringData = await response.Content.ReadAsStringAsync();
                JsonNode? json = JsonNode.Parse(stringData);

                return json;
            }
            catch (Exception err) {
                this.logger.LogError(err, "Error with communication with API server");
                return new JsonObject();
            }
        }
    }
}