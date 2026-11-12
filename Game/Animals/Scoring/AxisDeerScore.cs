using CreCraftStudios.HunterReborn.Gameserver.Extensions;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class AxisDeerScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            Animal animal = scoreInfo.GetAnimal();

            int points_left_count = Math.Clamp(animal.GetLeftAntler().GetPoints().Count(), 0, 3);
            int points_right_count = Math.Clamp(animal.GetRightAntler().GetPoints().Count(), 0, 3);

            float[] points_left = new float[4];
            float[] points_right = new float[4];

            for (int left_i = 0; left_i < points_left_count; left_i++)
            {
                points_left[left_i] = Utils.Round(animal.GetLeftAntler().GetPoints().Get(left_i).GetLength() / Utils.INCH);
            }

            for (int right_i = 0; right_i < points_right_count; right_i++)
            {
                points_right[right_i] = Utils.Round(animal.GetRightAntler().GetPoints().Get(right_i).GetLength() / Utils.INCH);
            }

            float circ_of_bur_left = Utils.Round(animal.GetLeftAntler().GetCircumferenceH1() / Utils.INCH);
            float circ_of_bur_right = Utils.Round(animal.GetRightAntler().GetCircumferenceH1() / Utils.INCH);

            float circ_of_main_beam_left = Utils.Round(animal.GetLeftAntler().GetCircumferenceH2() / Utils.INCH);
            float circ_of_main_beam_right = Utils.Round(animal.GetRightAntler().GetCircumferenceH2() / Utils.INCH);
            float inside_span_of_main_beams = Utils.Round(animal.GetInsideSpreadOfMainBeams() / Utils.INCH);

            float main_beam = points_left[0] + points_right[0];
            float tines1 = points_left[1] + points_right[1];
            float tines2 = points_left[2] + points_right[2];
            float tines3 = points_left[3] + points_right[3];
            float bur = circ_of_bur_left + circ_of_bur_right;
            float beam = circ_of_main_beam_left + circ_of_main_beam_right;

            return Utils.Round(main_beam + tines1 + tines2 + tines3 + bur + beam);
        }
    }
}