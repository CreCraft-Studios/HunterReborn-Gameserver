using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using CreCraftStudios.HunterReborn.Gameserver.Security.Cryptography;

namespace CreCraftStudios.HunterReborn.Gameserver.Game
{
    public class GameManager
    {
        private readonly Dictionary<string, Session> SESSIONS = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> PROFILES_TO_SESSIONS = new(StringComparer.OrdinalIgnoreCase);
        public readonly Config configs = new Config();

        public readonly ILogger<GameManager> logger;

        private static GameManager instance;

        public GameManager(ILogger<GameManager> logger) {
            this.logger = logger;
            instance = this;
        }

        public static GameManager Get() => instance;

        public void RegisterSession(Session session) {
            this.SESSIONS[session.HASHED_SESSION_TOKEN]= session;
            this.PROFILES_TO_SESSIONS[session.GetProfile().UUID]=session.HASHED_SESSION_TOKEN;
        }

        public Session? GetSessionAddHash(string session_token) {
            string token = Hash.SHA256(session_token);
            return this.GetSession(token);
        }

        public Session? GetSession(string session_token) {
            return this.SESSIONS.GetValueOrDefault(session_token.ToUpper());
        }

        public Session? GetSessionFromProfile(Profile profile) {
            return this.SESSIONS.GetValueOrDefault(this.PROFILES_TO_SESSIONS.GetValueOrDefault(profile.UUID));
        }

        public Session? GetSessionFromProfile(string UUID) {
            string? session_token = this.PROFILES_TO_SESSIONS.GetValueOrDefault(UUID);
            if (String.IsNullOrEmpty(session_token))
                return null;

            return this.SESSIONS.GetValueOrDefault(session_token);
        }

        public void End(Session session) {
            session.End();
            this.ClearSession(session);
        }

        public async Task<bool> EndAsync(Session session) {
            bool success = false;
            if (this.SESSIONS.ContainsKey(session.HASHED_SESSION_TOKEN))
                success = await this.SESSIONS[session.HASHED_SESSION_TOKEN].EndAsync();

            this.ClearSession(session);

            return success;
        }

        private void ClearSession(Session session) {
            this.PROFILES_TO_SESSIONS.Remove(session.GetProfile().UUID);
            this.SESSIONS.Remove(session.HASHED_SESSION_TOKEN);
        }
    }
}