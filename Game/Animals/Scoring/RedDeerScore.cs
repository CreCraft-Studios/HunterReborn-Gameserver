using CreCraftStudios.HunterReborn.Gameserver.Extensions;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class RedDeerScore
    {
        public static float GetScore(ScoreInfo scoreInfo)
        {
            Animal animal = scoreInfo.GetAnimal();

            float left_main_beam = animal.GetLeftAntler().GetPoints().Get(0).GetLength() / 1000;
            float right_main_beam = animal.GetRightAntler().GetPoints().Get(0).GetLength() / 1000;
            float main_average = Utils.Round(((left_main_beam + right_main_beam) / 2)) * 0.5f;

            float left_brow_tine = animal.GetLeftAntler().GetPoints().Get(1).GetLength() / 1000;
            float right_brow_tine = animal.GetRightAntler().GetPoints().Get(1).GetLength() / 1000;
            float brow_tine_average = Utils.Round((left_brow_tine + right_brow_tine) / 2) * 0.25f;

            float left_tray_tine = animal.GetLeftAntler().GetPoints().Get(2).GetLength() / 10;
            float right_tray_tine = animal.GetRightAntler().GetPoints().Get(2).GetLength() / 10;
            float tray_tine_average = Utils.Round((left_tray_tine + right_tray_tine) / 2) * 0.25f;

            float cir_1_average = Utils.Round((animal.GetLeftAntler().GetCircumferenceH1() + animal.GetRightAntler().GetCircumferenceH1()) / 2);
            float total_cir = Utils.Round(
                (animal.GetLeftAntler().GetCircumferenceH2() / 10) +
                (animal.GetLeftAntler().GetCircumferenceH3() / 10) +
                (animal.GetRightAntler().GetCircumferenceH2() / 10) +
                (animal.GetRightAntler().GetCircumferenceH3() / 10));

            float span_average = (animal.GetInsideSpreadOfMainBeams() / (
                (animal.GetLeftAntler().GetPoints().Get(0).GetLength() +
                animal.GetRightAntler().GetPoints().Get(0).GetLength()) / 2));

            int points = Utils.GetSpanPoints(span_average);
            int number_of_tines = (animal.GetLeftAntler().GetPoints().Count + animal.GetRightAntler().GetPoints().Count) - 2;

            float score = Utils.Round(main_average+
                brow_tine_average+
                tray_tine_average+
                cir_1_average+
                total_cir+
                points+
                number_of_tines);

            return score;
        }
    }
}