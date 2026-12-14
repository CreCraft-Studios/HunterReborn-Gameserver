using CreCraftStudios.HunterReborn.Gameserver.Enums;
using CreCraftStudios.HunterReborn.Gameserver.Extensions;
using CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals
{
    public class ScoreInfo
    {
        private readonly Animal animal;
        private string type = String.Empty;

        private float score;
        private string scoreText=String.Empty;

        private float css;

        public ScoreInfo(Animal animal)
        {
            this.animal = animal;
        }

        public Animal GetAnimal() => this.animal;

        public string GetScoreType() => this.type;

        public string GetScoreText() => (String.IsNullOrEmpty(this.scoreText)) ? $"Score: {this.score} {this.type}" : this.scoreText;

        public float GetScore() => this.score;

        public float GetCSS() => this.css;

        public void GenerateScore() {
            switch (this.animal.GetAnimalId()) {
                //Horns
                case AnimalId.ALPINE_IBEX:
                    this.score = AlpineIbexScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.BANTENG:
                    this.score = BantengScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.BIGHORN_SHEEP:
                    this.score = BighornSheepScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.BISON:
                    this.score = BantengScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.DALL_SHEEP:
                    this.score = DallSheepScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.FERAL_GOAT:
                    this.score = FeralGoatScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.WATER_BUFFALO:
                    this.score = WaterBuffaloScore.GetScore(this);
                    this.CalCss(this.score);
                    break;


                //antlers
                case AnimalId.AXIS_DEER:
                    if (this.animal.IsFemale())
                        break;

                    this.score = AxisDeerScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.BLACKTAIL_DEER_TYPICAL:
                case AnimalId.MULE_DEER_TYPICAL:
                case AnimalId.SITKA_DEER:
                case AnimalId.ROCKY_MOUNTAIN_ELK:
                case AnimalId.WHITETAIL_DEER_TYPICAL:
                    if (this.animal.IsFemale())
                        break;

                    this.score = BlacktailDeerScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.BLACKTAIL_DEER_NON_TYPICAL:
                case AnimalId.MULE_DEER_NON_TYPICAL:
                case AnimalId.WHITETAIL_DEER_NON_TYPICAL:
                    if (this.animal.IsFemale())
                        break;

                    this.score = BlacktailDeerScore.GetScoreNonTypical(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.FALLOW_DEER:
                    if (this.animal.IsFemale())
                        break;

                    this.score = FallowDeerScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.MOOSE:
                    if (this.animal.IsFemale())
                        break;

                    this.score = MooseScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.RED_DEER:
                    if (this.animal.IsFemale())
                        break;

                    this.score = RedDeerScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.ROOSEVELT_ELK:
                    if (this.animal.IsFemale())
                        break;

                    this.score = RooseveltElkScore.GetScore(this);
                    this.CalCss(this.score);
                    break;

                case AnimalId.RUSA_DEER:
                case AnimalId.SAMBAR_DEER:
                    if (this.animal.IsFemale())
                        break;

                    this.score = RusaDeerScore.GetScore(this);
                    this.CalCss(this.score);
                    break;


                //Tusks
                case AnimalId.WILD_BOAR:
                case AnimalId.FERAL_HOG:
                    float t1_left_length = Utils.Round(this.animal.GetLeftAntler().GetPoints().Get(0).GetLength() / Utils.INCH);
                    float t1_right_length = Utils.Round(this.animal.GetRightAntler().GetPoints().Get(0).GetLength() / Utils.INCH);
                    float t2_left_circ = Utils.Round(this.animal.GetLeftAntler().GetCircumferenceH1() / Utils.INCH);
                    float t2_right_circ = Utils.Round(this.animal.GetRightAntler().GetCircumferenceH1() / Utils.INCH);
                    float pib_weight = this.animal.GetWeight() / Utils.POUNDS;

                    float t1_total = (t1_left_length * 50) + (t1_right_length * 50);

                    if (pib_weight > t1_total)
                        this.type = "W";
                    else this.type = "T";

                    this.score = Utils.Round(pib_weight + t1_total + t2_left_circ + t2_right_circ);
                    this.CalCss(this.score);

                    break;


                //Weight
                //Score weight by pounds
                case AnimalId.ARCTIC_FOX:
                case AnimalId.COYOTE:
                case AnimalId.RED_FOX:
                case AnimalId.WEREWOLF:
                case AnimalId.WENDIGO:
                    float weight_pounds = Utils.Round((float)this.animal.GetWeight() / Utils.POUNDS);
                    this.score = weight_pounds;
                    this.CalCss(this.score);
                    break;


                //Score weight by KG
                case AnimalId.AMERICAN_BLACK_DUCK:
                case AnimalId.CANADA_GOOSE:
                case AnimalId.COTTONTAIL_RABBIT:
                case AnimalId.EUROPEAN_RABBIT:
                case AnimalId.GADWALL:
                case AnimalId.MAGPIE_GOOSE:
                case AnimalId.MALLARD:
                case AnimalId.NORTHERN_PINTAIL:
                case AnimalId.RED_KANGAROO:
                case AnimalId.ROCK_PTARMIGAN:
                case AnimalId.ROE_BIT:
                case AnimalId.SNOW_GOOSE:
                case AnimalId.SNOWSHOE_HARE:
                case AnimalId.WILLOW_PTARMIGAN:
                case AnimalId.WOOD_GROUSE:
                case AnimalId.WHITE_TAILED_PTARMIGAN:
                    float weight = Utils.Round((float)this.animal.GetWeight() / 1000f);
                    this.score= weight;
                    this.CalCss(this.score);
                    break;

                //Spurs
                case AnimalId.PHEASANT:
                    float tail = Utils.Round(this.animal.GetTail() / Utils.INCH);
                    float spur_left = Utils.Round((this.animal.GetLeftSpur() / 1000f) / Utils.INCH);
                    float spur_right = Utils.Round((this.animal.GetRightSpur() / 1000f) / Utils.INCH);
                    this.score = Utils.Round(tail + spur_left + spur_right);
                    this.CalCss(this.score);
                    break;

                case AnimalId.TURKEY:
                    if (this.animal.IsFemale())
                        break;

                    float turkey_weight = Utils.Round(this.animal.GetWeight() / Utils.POUNDS);
                    float turkey_spur_left = Utils.Round((this.animal.GetLeftSpur() / 1000f) / Utils.INCH);
                    float turkey_spur_right = Utils.Round((this.animal.GetRightSpur() / 1000f) / Utils.INCH);
                    float beard = Utils.Round(this.animal.GetBeard() / Utils.INCH);

                    this.score = Utils.Round(turkey_weight + ((turkey_spur_left + turkey_spur_right) * 10) + (beard * 2));
                    this.CalCss(this.score);
                    break;

                default:
                    CSS css = GetCSSInfo(this.animal.GetAnimalId());
                    Random random = new();
                    this.score = css.minimum_score + (random.NextSingle() * (css.maximum_score - css.minimum_score));
                    this.type = "(R)";
                    this.CalCss(this.score);
                    break;
            }
        }

        private void CalCss(float score) {
            CSS css = GetCSSInfo(this.animal.GetAnimalId());
            this.css = (float)Math.Round(((score - css.minimum_score) / (css.maximum_score - css.minimum_score) * 100 * css.multiplier), 1);
            float maxCss = ((css.maximum_score - css.minimum_score) / (css.maximum_score - css.minimum_score) * 100 * css.multiplier);
            maxCss += 20f;
            this.css = Math.Clamp(this.css, 0, maxCss);
        }

        private static CSS GetCSSInfo(AnimalId animalId) {

            switch (animalId) {
                case AnimalId.ALPINE_IBEX: return new(43, 290, .73f);
                case AnimalId.AMERICAN_BLACK_DUCK: return new(750, 1600, .4f);
                case AnimalId.ARCTIC_FOX: return new(3, 18, .75f);
                case AnimalId.AXIS_DEER: return new(20, 215, 1);
                case AnimalId.BANTENG: return new(70, 185, .45f);
                case AnimalId.BIGHORN_SHEEP: return new(20, 210, .73f);
                case AnimalId.BISON: return new(31, 130, .68f);
                case AnimalId.BLACK_BEAR: return new(12, 24, 1.35f);
                case AnimalId.BLACKTAIL_DEER_NON_TYPICAL:
                case AnimalId.BLACKTAIL_DEER_TYPICAL: return new(15, 200, 1.2f);
                case AnimalId.BOBCAT: return new(5.89f, 9.6f, 1.4f);
                case AnimalId.BROWN_BEAR: return new(16, 29, 1.26f);
                case AnimalId.CANADA_GOOSE: return new(2500, 9000, .4f);
                case AnimalId.COTTONTAIL_RABBIT: return new(800, 2000, .73f);
                case AnimalId.COYOTE: return new(33, 60, 1.4f);
                case AnimalId.DALL_SHEEP: return new(19, 221, .9f);
                case AnimalId.EURASIAN_LYNX: return new(5.5f, 11.4f, 1.6f);
                case AnimalId.EUROPEAN_RABBIT: return new(1100, 2500, .73f);
                case AnimalId.FALLOW_DEER: return new(25, 200, 1);
                case AnimalId.FERAL_GOAT: return new(10, 500, .73f);
                case AnimalId.FERAL_HOG: return new(300, 1230, .74f);
                case AnimalId.GADWALL: return new(650, 1400, .4f);
                case AnimalId.GREY_WOLF: return new(14, 17, .78f);
                case AnimalId.GRIZZLY_BEAR: return new(15, 28, 1.35f);
                case AnimalId.MAGPIE_GOOSE: return new(1500, 4000, .8f);
                case AnimalId.MALLARD: return new(680, 1600, .4f);
                case AnimalId.MOOSE: return new(65, 245, .95f);
                case AnimalId.MULE_DEER_NON_TYPICAL:
                case AnimalId.MULE_DEER_TYPICAL: return new(20, 246, 1.2f);
                case AnimalId.NORTHERN_PINTAIL: return new(450, 1400, .4f);
                case AnimalId.PHEASANT: return new(5, 30, .4f);
                case AnimalId.POLAR_BEAR: return new(22, 32, 1.16f);
                case AnimalId.PUMA: return new(11.8f, 15.7f, 1.7f);
                case AnimalId.RED_DEER: return new(70, 285, .97f);
                case AnimalId.RED_FOX: return new(4, 34, 1.3f);
                case AnimalId.RED_KANGAROO: return new(18, 91, .75f);
                case AnimalId.REINDEER: return new(75, 730, .7f);
                case AnimalId.ROCK_PTARMIGAN: return new(440, 640, .65f);
                case AnimalId.ROCKY_MOUNTAIN_ELK: return new(45, 500, .95f);
                case AnimalId.ROE_DEER: return new(25, 265, 1);
                case AnimalId.ROOSEVELT_ELK: return new(25, 436, .95f);
                case AnimalId.RUSA_DEER: return new(90, 210, 1.2f);
                case AnimalId.SAMBAR_DEER: return new(95, 260, 1.4f);
                case AnimalId.SITKA_DEER: return new(20, 120, 1);
                case AnimalId.SNOW_GOOSE: return new(2000, 4500, .8f);
                case AnimalId.SNOWSHOE_HARE: return new(800, 2000, .75f);
                case AnimalId.TURKEY: return new(23, 72, 1.4f);
                case AnimalId.WATER_BUFFALO: return new(95, 290, 1.1f);
                case AnimalId.WHITETAIL_DEER_NON_TYPICAL:
                case AnimalId.WHITETAIL_DEER_TYPICAL: return new(25, 215, 1.2f);
                case AnimalId.WHITE_TAILED_PTARMIGAN: return new(330, 480, .65f);
                case AnimalId.WILD_BOAR: return new(55, 1310, .75f);
                case AnimalId.WILLOW_PTARMIGAN: return new(430, 810, .65f);
                case AnimalId.WOOD_GROUSE: return new(1500, 7200, .4f);
                default:
                    return new(0, 0, 0);
            }

        }

        public class CSS {
            public readonly float minimum_score;
            public readonly float maximum_score;
            public readonly float multiplier;

            public CSS(float minimum_score, float maximum_score, float multiplier)
            {
                this.minimum_score = minimum_score;
                this.maximum_score = maximum_score;
                this.multiplier = multiplier;
            }
        }
    }
}