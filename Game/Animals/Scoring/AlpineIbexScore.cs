namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class AlpineIbexScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            Animal animal = scoreInfo.GetAnimal();
            float alpine_lgn_left = (int)Math.Floor(animal.GetLeftAntler().GetPoints()[0].GetLength() * animal.GetScale()) / 1000;
            float alpine_lgn_right = (int)Math.Floor(animal.GetRightAntler().GetPoints()[0].GetLength() * animal.GetScale()) / 1000;

            float alpine_average_length = (alpine_lgn_left + alpine_lgn_right) / 2;
            float alpine_circ_left = (int)Math.Floor(animal.GetLeftAntler().GetCircumferenceH1() * animal.GetScale()) / 10;
            float alpine_circ_right = (int)Math.Floor(animal.GetRightAntler().GetCircumferenceH1() * animal.GetScale()) / 10;
            float alpine_greatest_spread = (int)Math.Floor(animal.GetGreatestSpread() * animal.GetScale()) / 1000;
            int alpine_colour = Math.Clamp(animal.GetColour(), 0, 3);
            int alpine_ring_age = Math.Clamp(animal.GetAgeRings(), 0, 3);
            int alpine_curve = Math.Clamp(animal.GetHornCurve(), 0, 3);

            return Utils.Round(alpine_average_length + alpine_circ_left + alpine_circ_right + alpine_greatest_spread + alpine_colour + alpine_ring_age + alpine_curve);
        }
    }
}
