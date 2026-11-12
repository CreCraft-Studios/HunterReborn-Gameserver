using CreCraftStudios.HunterReborn.Gameserver.Game;
using System.Net;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.HttpRequests
{
    public class HTTPSessionRequests : HTTPRequests
    {
        private readonly Session session;

        public HTTPSessionRequests(Session session) : base(null) {
            this.session = session;
            this.client.DefaultRequestHeaders.Add("x-ses-token", this.session.API_SESSION_TOKEN);
        }

        public override async Task<JsonNode?> SendPostFormContentAsync(string path, Dictionary<string, string> data)
        {
            string test="";
            try
            {
                HttpResponseMessage response = await this.client.PostAsync($"{AppConfig.config["Requests:backend_url"]}{path}", new FormUrlEncodedContent(data));

                string stringData = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Returned json {stringData}");
                test = stringData;
                JsonNode? json = null;
                if (!string.IsNullOrWhiteSpace(stringData))
                {
                    json = JsonNode.Parse(stringData);
                    if (response.StatusCode != HttpStatusCode.OK) {
                        if (json["code"].GetValue<int>() == 404 || json["code"].GetValue<int>() == 4041)
                        {
                            await GameManager.Get().EndAsync(this.session);
                            return null;
                        }
                        else GameManager.Get().logger.LogError($"API Server responded with code {json["code"].GetValue<int>()}\nReason: {json["reason"].GetValue<string>()}");
                    }
                }

                response.EnsureSuccessStatusCode();
                return json;
            }
            catch (Exception err) {
                GameManager.Get().logger.LogError(err, $"Error with communication with API server with sessions.\nData: {test}");
                return null;
            }
        }
    }
}