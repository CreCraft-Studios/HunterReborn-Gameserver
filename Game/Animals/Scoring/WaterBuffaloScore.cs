using CreCraftStudios.HunterReborn.Gameserver.Extensions;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class WaterBuffaloScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            Animal animal = scoreInfo.GetAnimal();

            float left_horn_length = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetPoints().Get(0).GetLength() * animal.GetScale()) / Utils.INCH));
            float right_horn_length = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetPoints().Get(0).GetLength() * animal.GetScale()) / Utils.INCH));

            float left_circ_base = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH1() * animal.GetScale()) / Utils.INCH));
            float left_circ_1 = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH2() * animal.GetScale()) / Utils.INCH));
            float left_circ_2 = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH3() * animal.GetScale()) / Utils.INCH));
            float left_circ_3 = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH4() * animal.GetScale()) / Utils.INCH));

            float right_circ_base = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH1() * animal.GetScale()) / Utils.INCH));
            float right_circ_1 = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH2() * animal.GetScale()) / Utils.INCH));
            float right_circ_2 = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH3() * animal.GetScale()) / Utils.INCH));
            float right_circ_3 = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH4() * animal.GetScale()) / Utils.INCH));

            float length_dif = Math.Abs(left_horn_length - right_horn_length);
            float base_dif = Math.Abs(left_circ_base - right_circ_base);
            float circ_1_dif = Math.Abs(left_circ_1 - right_circ_1);
            float circ_2_dif = Math.Abs(left_circ_2 - right_circ_2);
            float circ_3_dif = Math.Abs(left_circ_3 - right_circ_3);

            float totals = left_horn_length + right_horn_length + left_circ_base + left_circ_1 + left_circ_2 + left_circ_3 + right_circ_base + right_circ_1 + right_circ_2 + right_circ_3;
            totals = totals - (length_dif + base_dif + circ_1_dif + circ_2_dif + circ_3_dif);

            return Utils.Round(totals);
        }
    }
}