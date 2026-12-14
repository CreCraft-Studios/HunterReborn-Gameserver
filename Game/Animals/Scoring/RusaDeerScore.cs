using CreCraftStudios.HunterReborn.Gameserver.Extensions;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class RusaDeerScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            Animal animal = scoreInfo.GetAnimal();

            float length_main_beam = Utils.Round((
                (int)Math.Floor((animal.GetLeftAntler().GetPoints().Get(0).GetLength() / Utils.INCH)) +
                (int)Math.Floor((animal.GetRightAntler().GetPoints().Get(0).GetLength() / Utils.INCH))));

            float length_tines_1 = Utils.Round((
                (int)Math.Floor((animal.GetLeftAntler().GetPoints().Get(1).GetLength() / Utils.INCH)) +
                (int)Math.Floor((animal.GetRightAntler().GetPoints().Get(1).GetLength() / Utils.INCH))));

            float length_tines_2 = Utils.Round((
                (int)Math.Floor((animal.GetLeftAntler().GetPoints().Get(2).GetLength() / Utils.INCH)) +
                (int)Math.Floor((animal.GetRightAntler().GetPoints().Get(2).GetLength() / Utils.INCH))));

            float cir_1 = Utils.Round(((animal.GetLeftAntler().GetCircumferenceH1() / Utils.INCH) +
                (animal.GetRightAntler().GetCircumferenceH1() / Utils.INCH)));

            float cir_2 = Utils.Round(((animal.GetLeftAntler().GetCircumferenceH1() / Utils.INCH) +
                (animal.GetRightAntler().GetCircumferenceH1() / Utils.INCH)));

            float span = Utils.Round((animal.GetInsideSpreadOfMainBeams() / Utils.INCH));

            float score = Utils.Round(length_main_beam +
                length_tines_1 +
                length_tines_2 +
                cir_1 +
                cir_2 +
                span);

            return score;
        }
    }
}