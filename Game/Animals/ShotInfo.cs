using CreCraftStudios.HunterReborn.Gameserver.Enums;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals
{
    public class ShotInfo
    {
        private readonly int player_x, player_y, player_z;

        private readonly int x, y, z;

        private readonly int organ_1, organ_2;

        private readonly int animal_state, player_pose;

        private readonly int weapon_id, scope_id, ammo_id;

        private readonly int distance_cms;

        public ShotInfo(int player_x, int player_y, int player_z, int x, int y, int z, int organ_1, int organ_2, int animal_state, int player_pose, int weapon_id, int scope_id, int ammo_id, int distance_cms)
        {
            this.player_x = player_x;
            this.player_y = player_y;
            this.player_z = player_z;
            this.x = x;
            this.y = y;
            this.z = z;
            this.organ_1 = organ_1;
            this.organ_2 = organ_2;
            this.animal_state = animal_state;
            this.player_pose = player_pose;
            this.weapon_id = weapon_id;
            this.scope_id = scope_id;
            this.ammo_id = ammo_id;
            this.distance_cms = distance_cms;
        }

        public int GetX() => this.x;
        public int GetY() => this.y;
        public int GetZ() => this.z;

        public int GetPlayerX() => this.player_x;
        public int GetPlayerY() =>this.player_y;
        public int GetPlayerZ() => this.player_z;

        public int GetOrgan1() => this.organ_1;
        public int GetOrgan2() => this.organ_2;
        public int GetAnimalState() => this.animal_state;
        public int GetPlayerPose() => this.player_pose;
        public int GetWeaponId() => this.weapon_id;
        public int GetScopeId() => this.scope_id;
        public int GetAmmoId() => this.ammo_id;
        public int GetDistanceInCms() => this.distance_cms;

        public JsonObject ToJson() {
            return new()
            {
                ["animal"] = new JsonObject
                {
                    ["x"] = this.GetX(),
                    ["y"] = this.GetY(),
                    ["z"] = this.GetZ(),
                    ["state"] = this.GetAnimalState(),
                    ["organ_1"]=this.GetOrgan1(),
                    ["organ_2"]=this.GetOrgan2()
                },
                ["player"] = new JsonObject
                {
                    ["x"] = this.GetPlayerX(),
                    ["y"] = this.GetPlayerY(),
                    ["z"] = this.GetPlayerZ(),
                    ["pose"] = this.GetPlayerPose()
                },
                ["weapon"] = new JsonObject {
                    ["weapon_id"]= this.GetWeaponId(),
                    ["scope_id"]=this.GetScopeId(),
                    ["ammo_id"]=this.GetAmmoId()
                },
                ["distance_cms"]=this.GetDistanceInCms()
            };
        }
    }
}