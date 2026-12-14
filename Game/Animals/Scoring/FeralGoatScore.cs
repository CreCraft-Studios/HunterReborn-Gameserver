using CreCraftStudios.HunterReborn.Gameserver.Extensions;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class FeralGoatScore
    {
        public static float GetScore(ScoreInfo info) {
            Animal animal = info.GetAnimal();

            float left_lng_horn = Utils.Round(animal.GetLeftAntler().GetPoints().Get(0).GetLength() / 1000);
            float right_lng_horn = Utils.Round(animal.GetRightAntler().GetPoints().Get(0).GetLength() / 1000);
            float horn_avg = Utils.Round((left_lng_horn + right_lng_horn) / 2);

            float left_cir = Utils.Round(animal.GetLeftAntler().GetCircumferenceH1() / 10);
            float right_cir = Utils.Round(animal.GetRightAntler().GetCircumferenceH1() / 10);

            float spread = Utils.Round(animal.GetGreatestSpread() / 10);

            int colour = Math.Clamp(animal.GetColour(), 0, 3);
            int age = Math.Clamp(animal.GetAgeRings(), 0, 3);
            int curve = Math.Clamp(animal.GetHornCurve(), 0, 3);

            return Utils.Round(horn_avg + left_cir + right_cir + spread + colour + age + curve);
        }
    }
}