namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class RooseveltElkScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            float score = BlacktailDeerScore.GetScore(scoreInfo);

            Animal animal = scoreInfo.GetAnimal();
            float leftCrowns = GetTotalCrowns(animal.GetLeftAntler(), animal.GetScale());
            float rightCrowns = GetTotalCrowns(animal.GetRightAntler(), animal.GetScale());

            score = Utils.Round((score + leftCrowns + rightCrowns));

            return score;
        }

        private static float GetTotalCrowns(Animal.Antler antler, float scale) {
            float total = 0;
            foreach (var item in antler.GetCrownsList()) {
                total = total + (int)Math.Floor(item * scale) / Utils.INCH;
            }

            return Utils.Round(total);
        }
    }
}
