using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Player
{
    public class Profile
    {
        private readonly Inventory inventory;

        public readonly string UUID;
        public readonly int USER_ID;
        public readonly string HOSTNAME;
        public readonly string USERNAME;

        private int gmsBalance;
        private bool needsToHandleUpdate = false;

        private readonly Timer timeoutTimer;
        private readonly object timerlock = new();

        private readonly TimeSpan timeout = TimeSpan.FromSeconds(AppConfig.config.GetValue<long>("config:ping_timeout"));
        private bool timeEnded;

        private readonly JsonArray updates = new();

        private Profile(string UUID, int USER_ID, string HOSTNAME, string USERNAME, Inventory inventory) { 
            this.gmsBalance = 0;

            this.UUID = UUID;
            this.USER_ID = USER_ID;
            this.HOSTNAME = HOSTNAME;
            this.USERNAME = USERNAME;

            this.inventory = inventory;

            this.timeoutTimer = new(OnTimeout, null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
            this.ResetTimeout();
        }

        public void ResetTimeout() {
            lock (this.timerlock) {
                if (this.timeEnded)
                    return;

                this.timeoutTimer.Change(this.timeout, Timeout.InfiniteTimeSpan);
            }
        }

        private void OnTimeout(object? state) {
            _ = this.HandleTimeoutAsync();
        }

        private async Task HandleTimeoutAsync() {
            lock (this.timerlock)
            {
                if (this.timeEnded)
                    return;

                this.timeEnded = true;
            }

            try
            {
                Session? session = GameManager.Get().GetSessionFromProfile(this);
                if (session == null)
                    return;

                Console.WriteLine("Performing to end hunt session as timed out");
                await GameManager.Get().EndAsync(session);
            }
            catch (Exception err)
            {
                GameManager.Get().logger.LogCritical($"Timeout exception when ending hunt session.\nMessage: {err.Message}");
            }
            finally {
                this.Dispose();
            }
        }

        public void Dispose() {
            lock (this.timerlock) {
                this.timeEnded = true;
                this.timeoutTimer.Dispose();
            }
        }

        public bool NeedsToHandleUpdate() =>this.needsToHandleUpdate;

        public void HandleUpdate(JsonArray _updates) {
            GameManager.Get().logger.LogDebug("Perform updates");
            _updates.Add(new JsonObject
            {
                ["amount"]=this.gmsBalance,
                ["type"]="gm",
                ["update"]=15
            });
            foreach (var item in this.updates)
            {
#if DEBUG
                GameManager.Get().logger.LogDebug($"Adding update to be sent to client: {item?.ToString()}");
#endif
                _updates.Add(item?.DeepClone());
            }
            this.updates.Clear();
            this.needsToHandleUpdate = false;
        }

        public void AddUpdate(JsonObject json) {
#if DEBUG
            GameManager.Get().logger.LogDebug($"Manual update to be added: {json.ToString()}");
#endif
            this.updates.Add(json);
            this.needsToHandleUpdate= true;
        }

        public void SetGms(int balance) { 
            this.gmsBalance = balance;
            this.needsToHandleUpdate = true;
        }

        public void AddGms(int amount) { 
            this.gmsBalance += amount;
            this.needsToHandleUpdate = true;
        }

        public int GetGms() {
            return this.gmsBalance;
        }

        public Inventory GetInventory() {
            return this.inventory;
        }

        public static Builder Create() {
            return new Builder();
        }

        public class Builder {
            private string? UUID;
            private int USER_ID;
            private string? HOSTNAME;
            private string? USERNAME;

            private Inventory? inventory;

            public Builder SetUUID(string UUID) {
                this.UUID = UUID;
                return this;
            }

            public Builder SetUser_ID(int user_id) { 
                this.USER_ID=user_id;
                return this;
            }

            public Builder SetHostname(string hostname) { 
                this.HOSTNAME=hostname;
                return this;
            }

            public Builder SetUsername(string username) { 
                this.USERNAME=username;
                return this;
            }

            public Builder SetInventory(Inventory inventory) { 
                this.inventory = inventory;
                return this;
            }

            public Profile Build() {
                if (this.UUID == null || this.USER_ID <0 || this.HOSTNAME == null | this.USERNAME == null || this.inventory == null)
                    throw new InvalidOperationException("Profile builder is missing required fields.");

                Profile profile = new Profile(this.UUID, this.USER_ID, this.HOSTNAME, this.USERNAME, this.inventory);
                return profile;
            }
        }
    }
}