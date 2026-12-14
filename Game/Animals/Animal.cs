using CreCraftStudios.HunterReborn.Gameserver.Enums;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals
{
    public class Animal
    {
        private AnimalId animalId;
        public readonly int individualId;

        private bool isFemale;

        private readonly ScoreInfo scoreInfo;
        private readonly List<ShotInfo> shotInfo;

        private bool isDisqualified = false;

        public Animal(int individualId) {
            this.individualId = individualId;
            this.scoreInfo = new(this);
            this.shotInfo = new();
        }

        public bool IsDisqualified() => this.isDisqualified;
        public void Disqualifiy() => this.isDisqualified = true;

        public JsonObject ToJson() {
            return new()
            {
                ["score"]=new JsonObject
                {
                    ["age_rings"] = this.GetAgeRings(),
                    ["beard"] = this.GetBeard(),
                    ["color"] = this.GetColour(),
                    ["coronets"] = this.GetCoronets(),
                    ["greatest_spread"] = this.GetGreatestSpread(),
                    ["horn_curve"] = this.GetHornCurve(),
                    ["inside_spread_of_main_beams"] = this.GetInsideSpreadOfMainBeams(),
                    ["left_spur"] = this.GetLeftSpur(),
                    ["pearling"] = this.GetPearling(),
                    ["right_spur"] = this.GetRightSpur(),
                    ["tail"] = this.GetTail(),
                    ["tip_to_tip_spread"] = this.GetTipToTipSpread(),
                    ["volume"] = this.GetVolume(),
                    ["weight"] = this.GetWeight(),
                    ["left_antler"] = this.GetLeftAntler().ToJson(),
                    ["right_antler"] = this.GetRightAntler().ToJson()
                },
                ["shots"]=this.GetShotInfoToJson(),
                ["data"]=new JsonObject
                {
                    ["score_percentage"] = this.GetScorePercentage(),
                    ["seed"] = this.GetAntlerSeed(),
                    ["texture"] = this.GetBaseTexture(),
                    ["harvest_value"] = this.GetHarvestValue(),
                    ["scale"] = this.GetScale(),
                    ["trophy_integrity"] = this.GetTrophyIntegrity(),
                    ["wound_time"] = this.GetWoundTime()
                }
            };
        }

        private JsonArray GetShotInfoToJson() {
            JsonArray array = new();
            foreach (var item in shotInfo)
            {
                array.Add(item.ToJson());
            }
            return array;
        }

        public ScoreInfo GetScoreInfo() => this.scoreInfo;
        public List<ShotInfo> GetShots() => this.shotInfo;

        public void AddShotInfo(ShotInfo shotInfo) => this.shotInfo.Add(shotInfo);

        public void SetAnimalId(AnimalId id) =>this.animalId = id;
        public AnimalId GetAnimalId() => this.animalId;

        public bool IsFemale() => this.isFemale;
        public void SetFemale() =>this.isFemale = true;

        public void SetScorePercentage(float percent) => this.score_percentage = percent;
        public float GetScorePercentage() => this.score_percentage;
        public void SetAntlerSeed(int seed) =>this.antler_seed = seed;
        public int GetAntlerSeed() => this.antler_seed;
        public void SetBaseTexture(string texture)=>this.texture = texture;
        public string GetBaseTexture() => this.texture;
        public void SetHarvestValue(int value)=>this.harvest_value = value;
        public int GetHarvestValue() => this.harvest_value;
        public void SetScale(float scale)=>this.scale = scale;
        public float GetScale() => this.scale;
        public void SetTrophyIntegrity(int integrity)=>this.trophy_integrity = integrity;
        public int GetTrophyIntegrity() => this.trophy_integrity;
        public void SetWoundTime(int time)=>this.wound_time = time;
        public int GetWoundTime() => this.wound_time;

        private float score_percentage=0;
        private int antler_seed=0;
        private string texture=string.Empty;
        private int harvest_value=0;
        private float scale=0;
        private int trophy_integrity=0;
        private int wound_time=0;

        private int weight;

        private int age_rings = 0;
        private int beard = 0;
        private int colour = 0;
        private int coronets = 0;
        private int greatest_spread = 0;
        private int horn_curve = 0;
        private int inside_spread_of_main_beams = 0;
        private int left_spur = 0;
        private int right_spur = 0;
        private int pearling = 0;
        private int tail = 0;

        private int tip_to_tip_spread = 0;

        private int volume = 0;

        private Antler right_antler=new();
        private Antler left_antler=new();

        public int GetWeight() => weight;
        public void SetWeight(int value) => weight = value;

        public int GetAgeRings() => age_rings;
        public void SetAgeRings(int value) => age_rings = value;

        public int GetBeard() => beard;
        public void SetBeard(int value) => beard = value;

        public int GetColour() => colour;
        public void SetColor(int value) => colour = value;

        public int GetCoronets() => coronets;
        public void SetCoronets(int value) => coronets = value;

        public int GetGreatestSpread() => greatest_spread;
        public void SetGreatestSpread(int value) => greatest_spread = value;

        public int GetHornCurve() => horn_curve;
        public void SetHornCurve(int value) => horn_curve = value;

        public int GetInsideSpreadOfMainBeams() => inside_spread_of_main_beams;
        public void SetInsideSpreadOfMainBeams(int value) => inside_spread_of_main_beams = value;

        public int GetLeftSpur() => left_spur;
        public void SetLeftSpur(int value) => left_spur = value;

        public int GetRightSpur() => right_spur;
        public void SetRightSpur(int value) => right_spur = value;

        public int GetPearling() => pearling;
        public void SetPearling(int value) => pearling = value;

        public int GetTail() => tail;
        public void SetTail(int value) => tail = value;

        public int GetTipToTipSpread() => tip_to_tip_spread;
        public void SetTipToTipSpread(int value) => tip_to_tip_spread = value;

        public int GetVolume() => volume;
        public void SetVolume(int value) => volume = value;

        public Antler GetRightAntler() => this.right_antler;
        public Antler GetLeftAntler () => this.left_antler;

        public void SetRightAntler(Antler antler) =>this.right_antler = antler;
        public void SetLeftAntler(Antler antler) =>this.left_antler = antler;

        public class Antler {
            private int average_radius = 0;
            private int brow_palm_width = 0;
            private int circumference_h1 = 0;
            private int circumference_h2 = 0;
            private int circumference_h3 = 0;
            private int circumference_h4 = 0;
            private int nof_brow_points = 0;
            private int nof_points_excluding_brows = 0;
            private int palm_length = 0;
            private int palm_width = 0;
            private int right_most_root_joint_pos_x = 0;
            private int top_palm_length = 0;
            private int top_palm_width = 0;

            private List<int> abnormals=new();
            private List<int> crowns = new();

            public JsonObject ToJson() {
                JsonObject json = new()
                {
                    ["average_radius"] = this.GetAverageRadius(),
                    ["brow_palm_width"]=this.GetBrowPalmWidth(),
                    ["circumference_h1"]=this.GetCircumferenceH1(),
                    ["circumference_h2"]=this.GetCircumferenceH2(),
                    ["circumference_h3"]=this.GetCircumferenceH3(),
                    ["circumference_h4"]=this.GetCircumferenceH4(),
                    ["nof_brow_points"]=this.GetNofBrowPoints(),
                    ["nof_points_excluding_brows"]=this.GetNofPointsExcludingBrows(),
                    ["palm_length"]=this.GetPalmLength(),
                    ["palm_width"]=this.GetPalmWidth(),
                    ["right_most_root_joint_pos_x"]=this.GetRightMostRootJointPosX(),
                    ["top_palm_length"]=this.GetTopPalmLength(),
                    ["top_palm_width"]=this.GetTopPalmWidth(),
                    ["abnormals"]=new JsonArray(this.abnormals.Select(n=>(JsonNode?)JsonValue.Create(n)).ToArray()),
                    ["crowns"]=new JsonArray(this.crowns.Select(n=>(JsonNode?)JsonValue.Create(n)).ToArray())
                };

                JsonArray array = new();
                foreach (var item in points)
                {
                    array.Add(item.ToJson());
                }
                json.Add("points", array);
                return json;
            }

            private List<Points> points = new();

            public int GetAverageRadius() => average_radius;
            public void SetAverageRadius(int value) => average_radius = value;

            public int GetBrowPalmWidth() => brow_palm_width;
            public void SetBrowPalmWidth(int value) => brow_palm_width = value;

            public int GetCircumferenceH1() => circumference_h1;
            public void SetCircumferenceH1(int value) => circumference_h1 = value;

            public int GetCircumferenceH2() => circumference_h2;
            public void SetCircumferenceH2(int value) => circumference_h2 = value;

            public int GetCircumferenceH3() => circumference_h3;
            public void SetCircumferenceH3(int value) => circumference_h3 = value;

            public int GetCircumferenceH4() => circumference_h4;
            public void SetCircumferenceH4(int value) => circumference_h4 = value;

            public int GetNofBrowPoints() => nof_brow_points;
            public void SetNofBrowPoints(int value) => nof_brow_points = value;

            public int GetNofPointsExcludingBrows() => nof_points_excluding_brows;
            public void SetNofPointsExcludingBrows(int value) => nof_points_excluding_brows = value;

            public int GetPalmLength() => palm_length;
            public void SetPalmLength(int value) => palm_length = value;

            public int GetPalmWidth() => palm_width;
            public void SetPalmWidth(int value) => palm_width = value;

            public int GetRightMostRootJointPosX() => right_most_root_joint_pos_x;
            public void SetRightMostRootJointPosX(int value) => right_most_root_joint_pos_x = value;

            public int GetTopPalmLength() => top_palm_length;
            public void SetTopPalmLength(int value) => top_palm_length = value;

            public int GetTopPalmWidth() => top_palm_width;
            public void SetTopPalmWidth(int value) => top_palm_width = value;

            public List<Points> GetPoints() => this.points;

            public void AddPoints(Points points) => this.points.Add(points);

            public void AddAbnormal(int length) => this.abnormals.Add(length);
            public void SetAbnormal(List<int> abnormals) => this.abnormals = abnormals;
            public List<int> GetAbnomalList() => this.abnormals;

            public void AddCrown(int length) =>this.crowns.Add(length);
            public void SetCrowns(List<int> crowns)=>this.crowns = crowns;
            public List<int> GetCrownsList() => this.crowns;
        }

        public class Points {
            private int length=0;
            private int type = 0;

            public Points(int length, int type)
            {
                this.length = length;
                this.type = type;
            }

            public int GetLength() => this.length;

            public int GetType() => this.type;

            public JsonObject ToJson() {
                return new()
                {
                    ["length"]=this.GetLength(),
                    ["type"]=this.GetType()
                };
            }
        }
    }
}