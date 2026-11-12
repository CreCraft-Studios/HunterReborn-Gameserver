namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class RooseveltElkScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            float score = BlacktailDeerScore.GetScore(scoreInfo);

            //Need to get crowns json name
            Animal animal = scoreInfo.GetAnimal();


            return score;
        }
    }
}
